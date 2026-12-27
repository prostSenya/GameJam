using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    /// <summary>Правила жарки: в первый раз блин комом с пояснениями, затем нужное число удачных.</summary>
    public class PancakeFrying
    {
        private readonly FryingPan _pan;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogueService;
        private readonly IExplanationOverlay _explanation;
        private readonly HashSet<DialogueAsset> _spokenHints = new();

        // После первого испорченного блина мама страхует игрока.
        private bool _isRescuing;

        public PancakeFrying(PancakeStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogueService, IExplanationOverlay explanation)
        {
            _pan = stage != null ? stage.Pan : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogueService = dialogueService ?? throw new ArgumentNullException(nameof(dialogueService));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
        }

        public async UniTask PlayAsync(Camera view, bool isFirstTime, CancellationToken cancellationToken)
        {
            PancakeConfig config = _staticData.Pancake;
            int goodPancakes = 0;

            if (isFirstTime)
            {
                await FryFirstAsync(config, view, cancellationToken);
            }

            while (goodPancakes < config.GoodPancakes)
            {
                if (await TryFryAsync(config, view, cancellationToken))
                {
                    goodPancakes++;
                }
                else
                {
                    _isRescuing = true;
                }
            }
        }

        private async UniTask FryFirstAsync(PancakeConfig config, Camera view, CancellationToken cancellationToken)
        {
            bool isPouring = false;
            bool isFlipping = false;
            Pancake pancake = null;

            await UniTask.WhenAll(PourAsync(),
                _explanation.ShowUntilAsync(config.PourExplanation, () => isPouring, cancellationToken));
            await UniTask.WhenAll(FlipAsync(), ExplainFlipAsync());

            // Мама могла ещё не договорить «Рано ещё».
            await UniTask.WaitWhile(() => _dialogueService.IsPlaying, cancellationToken: cancellationToken);
            await _dialogueService.PlayAsync(config.FirstPancakeDialogue, cancellationToken);
            await UniTask.WhenAll(
                _pan.DiscardAsync(pancake, cancellationToken),
                _dialogueService.PlayFromAsync(config.FirstPancakeAnswer, _daughter.MarkerPoint.position, cancellationToken));

            async UniTask PourAsync()
            {
                await _pan.WaitForClickAsync(view, cancellationToken);
                isPouring = true;
                pancake = await _pan.PourAsync(cancellationToken);
            }

            async UniTask FlipAsync()
            {
                await FrySideAsync(config, pancake, view, false, cancellationToken);
                isFlipping = true;
                await _pan.FlipAsync(pancake, true, cancellationToken);
            }

            // Субтитры занимают то же место, поэтому на время «Рано ещё» пояснение уходит и затем возвращается.
            async UniTask ExplainFlipAsync()
            {
                while (!isFlipping)
                {
                    await _explanation.ShowUntilAsync(config.FlipExplanation,
                        () => isFlipping || _dialogueService.IsPlaying, cancellationToken);
                    await UniTask.WaitWhile(() => !isFlipping && _dialogueService.IsPlaying,
                        cancellationToken: cancellationToken);
                }
            }
        }

        /// <returns>false, если блин подгорел.</returns>
        private async UniTask<bool> TryFryAsync(PancakeConfig config, Camera view, CancellationToken cancellationToken)
        {
            await _pan.WaitForClickAsync(view, cancellationToken);
            Pancake pancake = await _pan.PourAsync(cancellationToken);

            if (!await FrySideAsync(config, pancake, view, true, cancellationToken))
            {
                await _pan.DiscardAsync(pancake, cancellationToken);
                return false;
            }

            await _pan.FlipAsync(pancake, false, cancellationToken);

            if (!await FrySideAsync(config, pancake, view, true, cancellationToken))
            {
                await _pan.DiscardAsync(pancake, cancellationToken);
                return false;
            }

            await _pan.ServeAsync(pancake, cancellationToken);
            return true;
        }

        /// <summary>Ждёт, пока блин перевернут, снимут или он сгорит.</summary>
        /// <returns>false, если блин подгорел.</returns>
        private async UniTask<bool> FrySideAsync(PancakeConfig config, Pancake pancake, Camera view, bool canBurn,
            CancellationToken cancellationToken)
        {
            float time = 0f;
            var shownStage = FryingStage.Raw;

            while (true)
            {
                await UniTask.NextFrame(cancellationToken);

                time += Time.deltaTime;

                if (!canBurn)
                {
                    time = Mathf.Min(time, config.ReadyTime);
                }

                FryingStage stage = config.GetStage(time);

                pancake.SetHeat(time / config.BurntTime, stage != FryingStage.Raw);

                if (stage != shownStage)
                {
                    shownStage = stage;
                    _pan.ShowStage(stage);
                    WarnAbout(stage, config, cancellationToken);
                }

                if (time >= config.DiscardTime)
                {
                    return false;
                }

                if (_isRescuing && time >= config.RescueTime)
                {
                    return true;
                }

                if (!_pan.IsClicked(view))
                {
                    continue;
                }

                if (stage != FryingStage.Raw)
                {
                    return stage != FryingStage.Burnt;
                }

                if (!pancake.IsLifted)
                {
                    _pan.LiftEdgeAsync(pancake, cancellationToken).Forget();
                    SayHint(config.TooEarlyHint, cancellationToken);
                }
            }
        }

        private void WarnAbout(FryingStage stage, PancakeConfig config, CancellationToken cancellationToken)
        {
            if (stage == FryingStage.Darkening)
            {
                SayHint(config.DarkeningHint, cancellationToken);
            }
            else if (stage == FryingStage.Smoking)
            {
                SayHint(config.SmokingHint, cancellationToken);
            }
        }

        // Каждая подсказка звучит один раз. Если кто-то говорит, она пропускается, но сможет прозвучать позже.
        private void SayHint(DialogueAsset hint, CancellationToken cancellationToken)
        {
            if (!_dialogueService.IsPlaying && _spokenHints.Add(hint))
            {
                _dialogueService.PlayAsync(hint, cancellationToken).Forget();
            }
        }
    }
}
