using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    public class AppleEpisode
    {
        private readonly AppleStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogueService;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IExplanationOverlay _explanation;

        public AppleEpisode(AppleStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogueService, IPlayerProvider playerProvider, IGameHud hud,
            IExplanationOverlay explanation)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogueService = dialogueService ?? throw new ArgumentNullException(nameof(dialogueService));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            AppleConfig config = _staticData.Apple;

            _hud.ShowChapter(config.ChapterTitle);

            await StartCookingAsync(config, cancellationToken);
            await CutApplesAsync(config, cancellationToken);
            await GiveBowlAsync(config, cancellationToken);
            await SitOnSofaAsync(config, cancellationToken);
        }

        private static void PutInto(Transform item, Transform parent)
        {
            item.SetParent(parent, false);
            item.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        // Дочка убегает на кухню первой. Мама может дойти и раньше неё, тогда разговор ждёт обеих.
        private async UniTask StartCookingAsync(AppleConfig config, CancellationToken cancellationToken)
        {
            UniTask daughterArrival = _daughter.RunToAsync(_stage.DaughterPoint.position, cancellationToken);

            _hud.ShowTask(config.CookTask, _stage.WorktopMarkerPoint);

            // Включённый коллайдер столешницы закрывал бы дольки от мыши.
            _stage.Worktop.gameObject.SetActive(true);
            await _stage.Worktop.WaitAsync(config.CookPrompt, cancellationToken);
            _stage.Worktop.gameObject.SetActive(false);

            await daughterArrival;
            await _stage.CookZone.WaitForPlayerAsync(cancellationToken);
            _hud.HideTaskTarget();
            await FaceMomAsync(cancellationToken);
            await _dialogueService.PlayAsync(config.ArriveDialogue, cancellationToken);
        }

        private async UniTask CutApplesAsync(AppleConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            AppleBoard board = _stage.Board;

            player.SetControlEnabled(false);
            player.SetCloseUp(true);
            await player.Camera.MoveToAsync(board.View, cancellationToken);

            foreach (Apple apple in board.Apples)
            {
                // Вместо курсора за мышью следует нож.
                player.SetCursor(PlayerCursor.HiddenPointer);
                await board.PlaceAsync(apple, cancellationToken);
                _hud.ShowTask(config.CutTask);
                await UniTask.WhenAll(
                    board.CutAsync(apple, player.Camera.Camera, cancellationToken),
                    ExplainUntilAsync(config.CutExplanation, () => board.HasStartedCutting, cancellationToken));

                player.SetCursor(PlayerCursor.Dot);
                _hud.ShowTask(config.FillBowlTask);
                await UniTask.WhenAll(
                    board.FillBowlAsync(apple, player.Camera.Camera, cancellationToken),
                    ExplainUntilAsync(config.FillBowlExplanation, () => board.HasClickedSlices, cancellationToken));
            }

            player.SetCursor(PlayerCursor.Locked);

            await player.Camera.ReturnAsync(cancellationToken);
            PutInto(board.Bowl, player.CarryPoint);
            player.SetCloseUp(false);
            player.SetControlEnabled(true);
        }

        // Действие доступно сразу. Пояснение уходит, как только игрок сделал то, о чём в нём сказано, и больше не появляется.
        private async UniTask ExplainUntilAsync(string text, Func<bool> isDone, CancellationToken cancellationToken)
        {
            if (isDone())
            {
                return;
            }

            await _explanation.ShowAsync(text, ExplanationStyle.Light, cancellationToken);
            await UniTask.WaitUntil(isDone, cancellationToken: cancellationToken);
            await _explanation.HideAsync(cancellationToken);
        }

        private async UniTask GiveBowlAsync(AppleConfig config, CancellationToken cancellationToken)
        {
            _hud.ShowTask(config.GiveBowlTask, _daughter.MarkerPoint);
            await _daughter.Interaction.WaitAsync(config.GiveBowlPrompt, cancellationToken);
            _hud.HideTask();

            PutInto(_stage.Board.Bowl, _daughter.HandPoint);
            _daughter.SetCarrying(true);

            await FaceMomAsync(cancellationToken);
            await UniTask.Delay(TimeSpan.FromSeconds(config.BowlPause), cancellationToken: cancellationToken);
            await _dialogueService.PlayAsync(config.GiveBowlDialogue, cancellationToken);
        }

        private async UniTask SitOnSofaAsync(AppleConfig config, CancellationToken cancellationToken)
        {
            await UniTask.WhenAll(
                _dialogueService.PlayAsync(config.LeaveDialogue, cancellationToken),
                _daughter.RunToAsync(_stage.SofaApproach.position, cancellationToken));

            await _daughter.TurnToAsync(_stage.SofaSeat.forward, cancellationToken);
            _daughter.SetCarrying(false);
            PutInto(_stage.Board.Bowl, _stage.SofaBowlPoint);
            _daughter.SetPose(DaughterPose.Sitting);
            await _daughter.StepToAsync(_stage.SofaSeat.position, cancellationToken);
        }

        private UniTask FaceMomAsync(CancellationToken cancellationToken)
        {
            return _daughter.TurnToAsync(_playerProvider.Player.Position - _daughter.transform.position, cancellationToken);
        }
    }
}
