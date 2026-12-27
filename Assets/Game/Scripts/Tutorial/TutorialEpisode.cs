using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Choices;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Doors;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Tutorial
{
    // Начинается с чёрного экрана и им же заканчивается: мама закрыла глаза, дальше идут прятки.
    public class TutorialEpisode
    {
        // Меньшее смещение — не шаг игрока, а дрожание контроллера.
        private const float MinWalkedDistance = 0.1f;

        private readonly TutorialStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogueService;
        private readonly IThinkingService _thinkingService;
        private readonly IAudioService _audioService;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IObjectiveSounds _objectiveSounds;
        private readonly IScreenFade _screenFade;
        private readonly IScreenCaption _screenCaption;
        private readonly IExplanationOverlay _explanation;

        public TutorialEpisode(TutorialStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogueService, IThinkingService thinkingService, IAudioService audioService,
            IPlayerProvider playerProvider, IGameHud hud, IObjectiveSounds objectiveSounds,
            IScreenFade screenFade, IScreenCaption screenCaption, IExplanationOverlay explanation)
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
            _screenCaption = screenCaption ?? throw new ArgumentNullException(nameof(screenCaption));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            TutorialConfig config = _staticData.Tutorial;

            await WakeUpAsync(config, cancellationToken);
            await OpenDoorAsync(config, cancellationToken);
            await AnswerDaughterAsync(config, cancellationToken);
            await CloseEyesAsync(config, cancellationToken);
        }

        private async UniTask WakeUpAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _daughter.Place(_stage.DaughterPoint);
            _daughter.SetCoveringEyes(true);

            if (config.Music != null)
            {
                _audioService.PlayMusic(config.Music);
            }

            await _stage.RunSteps.PlayAsync(_audioService, config.RunSteps, cancellationToken);
            await _screenFade.FadeInAsync(config.WakeUpDuration, cancellationToken);
            await _screenCaption.PlayAsync(config.DateCaption, config.DateDuration, cancellationToken);
            _hud.ShowChapter(config.ChapterTitle);
            await KnockAsync(config, cancellationToken);
            await _dialogueService.PlayFromAsync(config.FirstCallDialogue, _stage.VoicePosition, cancellationToken);

            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        private async UniTask KnockAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            if (config.Knock == null)
            {
                return;
            }

            _audioService.PlayOneShotAt(config.Knock, _stage.KnockPosition, config.KnockDistance);
            await UniTask.Delay(TimeSpan.FromSeconds(config.Knock.MaxDuration), cancellationToken: cancellationToken);
        }

        private async UniTask OpenDoorAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            Door door = _stage.BedroomDoor;
            Vector3 startPosition = player.Position;

            await ShowHintUntilAsync(config.LookHint,
                () => player.Camera.IsInFrame(_stage.KnockPosition) || door.IsOpen, cancellationToken);

            UniTask guidance = door.IsOpen
                ? UniTask.CompletedTask
                : GuideToDoorAsync(config, player, startPosition, cancellationToken);

            await UniTask.WaitUntil(() => door.IsOpen, cancellationToken: cancellationToken);

            // Дочка стоит на пороге, закрывать дверь перед ней нельзя.
            door.SetLocked(true);
            _hud.HideTask();

            await guidance;
            await UniTask.WaitUntil(() => !door.IsMoving, cancellationToken: cancellationToken);
        }

        // Реплика, задача и подсказка появляются по очереди, чтобы игрок успел прочитать каждую.
        private async UniTask GuideToDoorAsync(TutorialConfig config, PlayerCharacter player, Vector3 startPosition,
            CancellationToken cancellationToken)
        {
            Door door = _stage.BedroomDoor;

            await _dialogueService.PlayFromAsync(config.SecondCallDialogue, _stage.VoicePosition, cancellationToken);

            if (door.IsOpen)
            {
                return;
            }

            _hud.ShowTask(config.OpenDoorTask, _stage.DoorMarkerPoint);

            float hintTime = Time.time + config.MoveHintDelay;
            bool HasWalked() => player.IsWalking || GetFlatDistance(player.Position, startPosition) > MinWalkedDistance
                || GetFlatDistance(player.Position, _stage.KnockPosition) <= player.ReachDistance || door.IsOpen;

            await UniTask.WaitUntil(() => Time.time >= hintTime || HasWalked(), cancellationToken: cancellationToken);
            await ShowHintUntilAsync(config.MoveHint, HasWalked, cancellationToken);
        }

        private async UniTask ShowHintUntilAsync(string hint, Func<bool> isDone, CancellationToken cancellationToken)
        {
            if (isDone())
            {
                return;
            }

            _hud.ShowHint(hint);

            try
            {
                await UniTask.WaitUntil(isDone, cancellationToken: cancellationToken);
            }
            finally
            {
                _hud.HideHint();
            }
        }

        private static float GetFlatDistance(Vector3 from, Vector3 to)
        {
            return Vector2.Distance(new Vector2(from.x, from.z), new Vector2(to.x, to.z));
        }

        private async UniTask AnswerDaughterAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            await _dialogueService.PlayAsync(config.QuestionDialogue, cancellationToken);
            await ExplainThinkingAsync(config, cancellationToken);

            ChoiceOption choice = await _thinkingService.ThinkAsync(config.ThinkDialogue, config.SeeChoice,
                config.PlayAlongChoice, cancellationToken);

            if (choice == ChoiceOption.First)
            {
                await SeeDaughterAsync(config, cancellationToken);
            }
            else
            {
                await PlayAlongAsync(config, cancellationToken);
            }
        }

        // Управление отключено: игрок может только прочитать пояснение и нажать Q.
        private async UniTask ExplainThinkingAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetMovementEnabled(false);
            player.SetLookEnabled(false);
            await _explanation.ShowAsync(config.ThinkExplanation, ExplanationStyle.Dark, cancellationToken);
            await WaitAtThresholdAsync(_stage.ThinkPoint, _stage.ThinkPoint.WaitAsync(cancellationToken));
            await _explanation.HideAsync(cancellationToken);
            player.SetLookEnabled(true);
            player.SetMovementEnabled(true);
        }

        private async UniTask SeeDaughterAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            await _dialogueService.PlayAsync(config.SeeDialogue, cancellationToken);

            _daughter.SetCoveringEyes(false);
            _daughter.SetLookingDown(true);
            await _dialogueService.PlayAsync(config.ForgotDialogue, cancellationToken);
            _daughter.SetLookingDown(false);
        }

        private async UniTask PlayAlongAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            await _dialogueService.PlayAsync(config.PlayAlongDialogue, cancellationToken);

            _daughter.SetCoveringEyes(false);
            await _dialogueService.PlayAsync(config.BooDialogue, cancellationToken);
            await _dialogueService.PlayAsync(config.ScaredDialogue, cancellationToken);
            await LaughAsync(cancellationToken);
        }

        // Тот же смешок игрок услышит из укрытия в прятках.
        private async UniTask LaughAsync(CancellationToken cancellationToken)
        {
            AudioAsset laugh = _staticData.HideAndSeek.Laugh;

            if (laugh == null)
            {
                return;
            }

            _audioService.PlayOneShotAt(laugh, _stage.VoicePosition, _staticData.HideAndSeek.LaughDistance);
            await UniTask.Delay(TimeSpan.FromSeconds(laugh.MaxDuration), cancellationToken: cancellationToken);
        }

        private async UniTask CloseEyesAsync(TutorialConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            await _dialogueService.PlayAsync(config.InviteDialogue, cancellationToken);
            await WaitAtThresholdAsync(_stage.CloseEyesPoint,
                _stage.CloseEyesPoint.WaitAsync(config.CloseEyesPrompt, cancellationToken));

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _hud.HideChapter();
            _objectiveSounds.PlayChapterCompleted();
            await _screenFade.FadeOutAsync(config.CloseEyesDuration, cancellationToken);
        }

        private async UniTask WaitAtThresholdAsync(Component point, UniTask action)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetFocus(point);
            await action;
            player.SetFocus(null);
        }
    }
}
