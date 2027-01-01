using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Choices;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Начинается на чёрном экране: мама уже закрыла глаза.
    public class HideAndSeekEpisode
    {
        private readonly HideAndSeekStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogueService;
        private readonly IThinkingService _thinkingService;
        private readonly IAudioService _audioService;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IObjectiveSounds _objectiveSounds;
        private readonly IScreenFade _screenFade;
        private readonly StoryProgress _storyProgress;

        public HideAndSeekEpisode(HideAndSeekStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogueService, IThinkingService thinkingService, IAudioService audioService,
            IPlayerProvider playerProvider, IGameHud hud, IObjectiveSounds objectiveSounds,
            IScreenFade screenFade, StoryProgress storyProgress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogueService = dialogueService ?? throw new ArgumentNullException(nameof(dialogueService));
            _thinkingService = thinkingService ?? throw new ArgumentNullException(nameof(thinkingService));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _objectiveSounds = objectiveSounds ?? throw new ArgumentNullException(nameof(objectiveSounds));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _storyProgress = storyProgress ?? throw new ArgumentNullException(nameof(storyProgress));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            HideAndSeekConfig config = _staticData.HideAndSeek;
            HidingSpot daughterSpot = _stage.DaughterSpot;

            await CountAsync(daughterSpot, config, cancellationToken);
            await _stage.StartZone.WaitForPlayerAsync(cancellationToken);

            _hud.ShowTask(config.FindTask);
            await SearchAsync(daughterSpot, config, cancellationToken);
            _hud.HideTask();

            _storyProgress.DaughterFoundAt = daughterSpot.Place;

            await MeetAsync(daughterSpot, config, cancellationToken);
            _objectiveSounds.PlayChapterCompleted();
        }

        // Дочка прячется, пока экран чёрный.
        private async UniTask CountAsync(HidingSpot daughterSpot, HideAndSeekConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _daughter.Place(daughterSpot.DaughterPoint);
            _stage.BedroomDoor.CloseImmediately();
            _stage.BedroomDoor.SetLocked(false);
            player.Teleport(_stage.CountPoint);

            await UniTask.WhenAll(
                _dialogueService.PlayAsync(config.CountDialogue, cancellationToken),
                _stage.RunSteps.PlayAsync(_audioService, config.RunSteps, cancellationToken));

            _hud.ShowChapter(config.ChapterTitle);
            await UniTask.WhenAll(
                _dialogueService.PlayAsync(config.StartDialogue, cancellationToken),
                _screenFade.FadeInAsync(config.OpenEyesDuration, cancellationToken));

            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        private async UniTask SearchAsync(HidingSpot daughterSpot, HideAndSeekConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            var laughter = new DaughterLaughter(_audioService, config, player, daughterSpot.DaughterPoint.position);
            using var laughing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            laughter.RunAsync(laughing.Token).Forget();

            foreach (HidingSpot spot in _stage.Spots)
            {
                spot.StartSearch();
            }

            HidingSpot checkedSpot;

            do
            {
                checkedSpot = await ChooseSpotAsync(daughterSpot, laughter, config, cancellationToken);

                if (checkedSpot == daughterSpot)
                {
                    laughing.Cancel();
                    laughter.PlayFound();
                }

                player.SetControlEnabled(false);
                await checkedSpot.RevealAsync(player, cancellationToken);
                player.SetControlEnabled(true);

                if (checkedSpot != daughterSpot)
                {
                    // Реплика звучит на ходу, поиск её не ждёт.
                    _dialogueService.PlayAsync(config.EmptyDialogue, cancellationToken).Forget();
                }
            }
            while (checkedSpot != daughterSpot);

            foreach (HidingSpot spot in _stage.Spots)
            {
                spot.EndSearch();
            }

            _storyProgress.IsTrickAnswered = laughter.IsTrickAnswered;
        }

        // Ждёт, пока игрок решит заглянуть в укрытие. Подыграть можно сколько угодно раз.
        private async UniTask<HidingSpot> ChooseSpotAsync(HidingSpot daughterSpot, DaughterLaughter laughter,
            HideAndSeekConfig config, CancellationToken cancellationToken)
        {
            while (true)
            {
                (HidingSpot spot, bool isThinking) = await WaitForSpotAsync(cancellationToken);

                await WaitForDialogueAsync(cancellationToken);

                if (!isThinking)
                {
                    return spot;
                }

                ChoiceOption choice = await _thinkingService.ThinkAsync(config.ThinkDialogue, config.LookChoice,
                    config.PlayAlongChoice, cancellationToken);

                if (choice == ChoiceOption.First)
                {
                    return spot;
                }

                await _dialogueService.PlayAsync(config.PlayAlongDialogue, cancellationToken);

                if (spot == daughterSpot)
                {
                    laughter.StartTrick();
                }
            }
        }

        // Игрок мог дойти до следующего укрытия раньше, чем мама договорила у пустого.
        private async UniTask WaitForDialogueAsync(CancellationToken cancellationToken)
        {
            if (!_dialogueService.IsPlaying)
            {
                return;
            }

            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(false);
            await UniTask.WaitWhile(() => _dialogueService.IsPlaying, cancellationToken: cancellationToken);
            player.SetControlEnabled(true);
        }

        private async UniTask<(HidingSpot Spot, bool IsThinking)> WaitForSpotAsync(CancellationToken cancellationToken)
        {
            var action = new UniTaskCompletionSource<(HidingSpot, bool)>();

            void OnChecked(HidingSpot spot)
            {
                action.TrySetResult((spot, false));
            }

            void OnConsidered(HidingSpot spot)
            {
                action.TrySetResult((spot, true));
            }

            foreach (HidingSpot spot in _stage.Spots)
            {
                spot.Checked += OnChecked;
                spot.Considered += OnConsidered;
            }

            try
            {
                return await action.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                foreach (HidingSpot spot in _stage.Spots)
                {
                    spot.Checked -= OnChecked;
                    spot.Considered -= OnConsidered;
                }
            }
        }

        private async UniTask MeetAsync(HidingSpot spot, HideAndSeekConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _daughter.RiseToAsync(spot.FoundPosition, cancellationToken).Forget();
            _daughter.TurnToAsync(player.Position - spot.DaughterPoint.position, cancellationToken).Forget();
            await _dialogueService.PlayAsync(config.FoundDialogue, cancellationToken);

            // Дальше дочка бежит по навигации, а укрытие стоит вне неё.
            Vector3 exitPosition = spot.GetExitPosition(player.Position);

            await _daughter.TurnToAsync(exitPosition - _daughter.transform.position, cancellationToken);
            await _daughter.StepToAsync(exitPosition, cancellationToken);
        }
    }
}
