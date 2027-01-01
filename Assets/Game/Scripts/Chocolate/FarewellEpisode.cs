using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Choices;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Chocolate
{
    // Мама вспоминает, что забыла купить шоколад, и прощается с дочкой у двери.
    public class FarewellEpisode
    {
        private readonly FarewellStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IThinkingService _thinking;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly StoryProgress _progress;

        public FarewellEpisode(FarewellStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogues, IThinkingService thinking, IPlayerProvider playerProvider, IGameHud hud,
            StoryProgress progress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _thinking = thinking ?? throw new ArgumentNullException(nameof(thinking));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        /// <summary>Заканчивается, когда мама попрощалась. Задача остаётся на экране, дальше мама открывает дверь.</summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            ChocolateConfig config = _staticData.Chocolate;

            _hud.ShowChapter(config.ChapterTitle);
            await _dialogues.PlayAsync(config.ForgottenDialogue, cancellationToken);

            _hud.ShowTask(config.BuyTask, _daughter.MarkerPoint);
            await GoToDoorAsync(cancellationToken);
            await SayGoodbyeAsync(config, cancellationToken);

            _hud.ShowTask(config.BuyTask, _stage.DoorMarkerPoint);
            _progress.IsLeftForChocolate = true;
        }

        private async UniTask GoToDoorAsync(CancellationToken cancellationToken)
        {
            await _daughter.RunToAsync(_stage.DaughterPoint.position, cancellationToken);
            await _daughter.TurnToAsync(_stage.DaughterPoint.forward, cancellationToken);
        }

        private async UniTask SayGoodbyeAsync(ChocolateConfig config, CancellationToken cancellationToken)
        {
            bool isThinking = await WaitForActionAsync(config, cancellationToken);

            _hud.HideTask();

            ChoiceOption choice = isThinking
                ? await _thinking.ThinkAsync(config.ThinkDialogue, config.GoodbyeAction, config.HugAction, cancellationToken)
                : ChoiceOption.First;

            if (choice == ChoiceOption.Second)
            {
                await HugAsync(config, cancellationToken);
            }
            else
            {
                await WaveAsync(config, cancellationToken);
            }

            await _dialogues.PlayAsync(config.WaitDialogue, cancellationToken);
        }

        // Возвращает true, если игрок решил задуматься.
        private async UniTask<bool> WaitForActionAsync(ChocolateConfig config, CancellationToken cancellationToken)
        {
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            _stage.Interaction.gameObject.SetActive(true);

            int action = await UniTask.WhenAny(
                _stage.Interaction.WaitAsync(config.GoodbyeAction, waiting.Token),
                _stage.ThinkPoint.WaitAsync(waiting.Token));

            waiting.Cancel();
            _stage.Interaction.gameObject.SetActive(false);

            return action == 1;
        }

        private async UniTask WaveAsync(ChocolateConfig config, CancellationToken cancellationToken)
        {
            Vector3 direction = _playerProvider.Player.Position - _daughter.transform.position;

            await UniTask.WhenAll(
                _daughter.TurnToAsync(direction, cancellationToken),
                _dialogues.PlayAsync(config.GoodbyeDialogue, cancellationToken),
                _daughter.WaveCarriedAsync(config.WaveDuration, cancellationToken));
        }

        // Мама приседает, дочка подходит вплотную. Заяц оказывается между ними.
        private async UniTask HugAsync(ChocolateConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            Vector3 startPosition = _daughter.transform.position;
            Vector3 direction = Vector3.ProjectOnPlane(startPosition - player.Position, Vector3.up).normalized;
            Vector3 hugPosition = player.Position + direction * config.HugDistance;

            hugPosition.y = startPosition.y;
            player.SetControlEnabled(false);
            player.SetLookEnabled(false);

            await UniTask.WhenAll(
                _daughter.TurnToAsync(-direction, cancellationToken),
                player.LookAtAsync(hugPosition + (_daughter.MarkerPoint.position - startPosition) * 0.75f,
                    config.HugMoveDuration, cancellationToken));
            await UniTask.WhenAll(
                _daughter.StepToAsync(hugPosition, cancellationToken),
                player.Camera.TiltAsync(0f, config.HugDrop, config.HugMoveDuration, cancellationToken),
                _dialogues.PlayAsync(config.HugDialogue, cancellationToken));
            await UniTask.Delay(TimeSpan.FromSeconds(config.HugPause), cancellationToken: cancellationToken);
            await UniTask.WhenAll(
                _daughter.StepToAsync(startPosition, cancellationToken),
                player.Camera.TiltAsync(0f, 0f, config.HugMoveDuration, cancellationToken));

            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }
    }
}
