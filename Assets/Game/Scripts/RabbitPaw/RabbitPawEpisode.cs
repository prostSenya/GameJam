using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Choices;
using Game.Scripts.Common;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Мама вернулась с улицы. Дочка ждёт на кухне с зайцем, у которого оторвалась лапка.
    public class RabbitPawEpisode
    {
        private readonly RabbitPawStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IThinkingService _thinking;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IExplanationOverlay _explanation;
        private readonly IObjectiveSounds _objectiveSounds;
        private readonly StoryProgress _progress;

        public RabbitPawEpisode(RabbitPawStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogues, IThinkingService thinking, IPlayerProvider playerProvider, IGameHud hud,
            IExplanationOverlay explanation, IObjectiveSounds objectiveSounds, StoryProgress progress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _thinking = thinking ?? throw new ArgumentNullException(nameof(thinking));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
            _objectiveSounds = objectiveSounds ?? throw new ArgumentNullException(nameof(objectiveSounds));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        /// <summary>Сажает дочку к столу. Вызывается, пока экран чёрный.</summary>
        public void Prepare()
        {
            _stage.ShowTornRabbit();
            _daughter.Place(_stage.DaughterSeat);
            _daughter.SetCarrying(false);
            _daughter.SetPose(DaughterPose.Kneeling);
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            RabbitPawConfig config = _staticData.RabbitPaw;
            PlayerCharacter player = _playerProvider.Player;

            _hud.ShowChapter(config.ChapterTitle);
            _hud.ShowTask(config.ApproachTask, _stage.MarkerPoint);
            await _dialogues.PlayAsync(config.TornPawDialogue, cancellationToken);
            await ComfortAsync(config, cancellationToken);

            player.SetControlEnabled(false);
            player.SetCloseUp(true);
            ThreadSpool spool = await ChooseThreadAsync(config, player, cancellationToken);
            await SewAsync(config, player, spool, cancellationToken);
            await CompareScarsAsync(config, player, cancellationToken);
            await GiveRabbitAsync(config, player, cancellationToken);
            player.SetCloseUp(false);
            player.SetControlEnabled(true);

            _objectiveSounds.PlayChapterCompleted();
        }

        private async UniTask ComfortAsync(RabbitPawConfig config, CancellationToken cancellationToken)
        {
            bool isThinking = await WaitForActionAsync(config, cancellationToken);

            _hud.HideTask();

            ChoiceOption choice = isThinking
                ? await _thinking.ThinkAsync(config.ThinkDialogue, config.ComfortAction, config.JokeAction, cancellationToken)
                : ChoiceOption.First;

            bool isJoking = choice == ChoiceOption.Second;

            await _dialogues.PlayAsync(isJoking ? config.JokeDialogue : config.ComfortDialogue, cancellationToken);
            _daughter.SetPose(DaughterPose.HoldingPaw);
            await _dialogues.PlayAsync(isJoking ? config.JokeAnswerDialogue : config.ComfortAnswerDialogue, cancellationToken);
        }

        // Возвращает true, если игрок решил задуматься.
        private async UniTask<bool> WaitForActionAsync(RabbitPawConfig config, CancellationToken cancellationToken)
        {
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            int action = await UniTask.WhenAny(
                _stage.Interaction.WaitAsync(config.ComfortAction, waiting.Token),
                _stage.ThinkPoint.WaitAsync(waiting.Token));

            waiting.Cancel();
            _stage.Interaction.gameObject.SetActive(false);

            return action == 1;
        }

        private async UniTask<ThreadSpool> ChooseThreadAsync(RabbitPawConfig config, PlayerCharacter player,
            CancellationToken cancellationToken)
        {
            await UniTask.WhenAll(
                player.Camera.MoveToAsync(_stage.ThreadView, cancellationToken),
                _dialogues.PlayAsync(config.AskThreadDialogue, cancellationToken));

            _hud.ShowTask(config.ChooseThreadTask);
            player.SetCursor(PlayerCursor.Dot);
            ThreadSpool spool = await _stage.Sewing.ChooseThreadAsync(player.Camera.Camera, cancellationToken);
            player.SetCursor(PlayerCursor.HiddenPointer);
            _hud.HideTask();

            _daughter.SetPose(DaughterPose.PointingAtThread);
            await _dialogues.PlayAsync(config.ThreadChosenDialogue, cancellationToken);
            _daughter.SetPose(DaughterPose.HoldingPaw);

            return spool;
        }

        private async UniTask SewAsync(RabbitPawConfig config, PlayerCharacter player, ThreadSpool spool,
            CancellationToken cancellationToken)
        {
            PawSewing sewing = _stage.Sewing;

            await player.Camera.MoveToAsync(_stage.SewingView, cancellationToken);

            // Вместо курсора за мышью следует игла.
            _hud.ShowTask(config.SewTask);
            await UniTask.WhenAll(
                sewing.SewAsync(spool.ThreadMaterial, player.Camera.Camera, cancellationToken),
                _explanation.ShowUntilAsync(config.SewExplanation, () => sewing.HasStartedSewing, cancellationToken));

            _hud.HideTask();
            player.SetCursor(PlayerCursor.Locked);
            _progress.PawThread = spool.Color;
        }

        private async UniTask CompareScarsAsync(RabbitPawConfig config, PlayerCharacter player,
            CancellationToken cancellationToken)
        {
            _daughter.SetPose(DaughterPose.ShowingScar);
            await player.Camera.MoveToAsync(_stage.ScarView, cancellationToken);
            await UniTask.Delay(TimeSpan.FromSeconds(config.ScarsPause), cancellationToken: cancellationToken);
            await _dialogues.PlayAsync(config.ScarsDialogue, cancellationToken);
        }

        // Дочка слезает со стула уже с зайцем в руках.
        private async UniTask GiveRabbitAsync(RabbitPawConfig config, PlayerCharacter player,
            CancellationToken cancellationToken)
        {
            Transform rabbit = _stage.Rabbit.transform;

            _daughter.SetPose(DaughterPose.Standing);
            _daughter.SetCarrying(true);
            rabbit.SetParent(_daughter.HandPoint, true);

            await UniTask.WhenAll(
                player.Camera.ReturnAsync(cancellationToken),
                MoveToHandAsync(rabbit, config.TakeRabbitDuration, cancellationToken),
                StepDownAsync(player, cancellationToken));
        }

        private async UniTask StepDownAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            Vector3 standPosition = Points.GetFarthest(_stage.DaughterStandPoints, player.Position);

            await _daughter.StepToAsync(standPosition, cancellationToken);
            await _daughter.TurnToAsync(player.Position - standPosition, cancellationToken);
        }

        // Рука движется вместе с дочкой, поэтому путь считается от неё.
        private static UniTask MoveToHandAsync(Transform rabbit, float duration, CancellationToken cancellationToken)
        {
            Vector3 startPosition = rabbit.localPosition;
            Quaternion startRotation = rabbit.localRotation;

            return SmoothTransition.RunAsync(duration, progress => rabbit.SetLocalPositionAndRotation(
                Vector3.Lerp(startPosition, Vector3.zero, progress),
                Quaternion.Slerp(startRotation, Quaternion.identity, progress)), cancellationToken);
        }
    }
}
