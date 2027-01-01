using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Daughters;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    public class PancakeEpisode
    {
        private readonly PancakeStage _stage;
        private readonly PancakeFrying _frying;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IObjectiveSounds _objectiveSounds;
        private readonly IExplanationOverlay _explanation;

        public PancakeEpisode(PancakeStage stage, PancakeFrying frying, Daughter daughter, IStaticDataService staticData,
            IPlayerProvider playerProvider, IGameHud hud, IObjectiveSounds objectiveSounds,
            IExplanationOverlay explanation)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _frying = frying ?? throw new ArgumentNullException(nameof(frying));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _objectiveSounds = objectiveSounds ?? throw new ArgumentNullException(nameof(objectiveSounds));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            PancakeConfig config = _staticData.Pancake;

            _hud.ShowChapter(config.ChapterTitle);

            await MixDoughAsync(config, true, cancellationToken);
            await FryAsync(config, true, cancellationToken);
            await LeaveCloseUpAsync(cancellationToken);
            await ReadNoteAsync(config, cancellationToken);
            await UniTask.WhenAll(
                SendDaughterToDoorAsync(cancellationToken),
                GoToDoorAsync(config, cancellationToken));
            _objectiveSounds.PlayChapterCompleted();
        }

        /// <summary>Те же блины, но мама уже знает, как их печь: без пояснений и без первого блина комом.</summary>
        public async UniTask CookAgainAsync(CancellationToken cancellationToken)
        {
            PancakeConfig config = _staticData.Pancake;

            _hud.ShowChapter(config.ChapterTitle);

            await MixDoughAsync(config, false, cancellationToken);
            await FryAsync(config, false, cancellationToken);
            await LeaveCloseUpAsync(cancellationToken);
            _hud.HideTask();
            _objectiveSounds.PlayChapterCompleted();
        }

        private async UniTask MixDoughAsync(PancakeConfig config, bool isFirstTime, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            Camera view = player.Camera.Camera;
            DoughTable table = _stage.Table;

            _hud.ShowTask(config.MixTask, _stage.WorktopMarkerPoint);
            await WaitAtAsync(_stage.Worktop, config.MixPrompt, cancellationToken);

            await UniTask.WhenAll(
                table.PlaceBowlAsync(cancellationToken),
                EnterCloseUpAsync(table.View, cancellationToken));

            player.SetCursor(PlayerCursor.Dot);
            await UniTask.WhenAll(
                table.AddIngredientsAsync(view, cancellationToken),
                _explanation.ShowUntilAsync(config.IngredientsExplanation, () => !isFirstTime || table.HasAddedIngredient,
                    cancellationToken));

            // Вместо курсора за мышью следует венчик.
            player.SetCursor(PlayerCursor.HiddenPointer);
            await UniTask.WhenAll(
                table.StirAsync(config.StirTurns, view, cancellationToken),
                _explanation.ShowUntilAsync(config.StirExplanation, () => !isFirstTime || table.HasStartedStirring,
                    cancellationToken));

            await LeaveCloseUpAsync(cancellationToken);
            player.Hands.Take(table.Bowl);
        }

        private async UniTask FryAsync(PancakeConfig config, bool isFirstTime, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            FryingPan pan = _stage.Pan;

            _hud.ShowTask(config.FryTask, _stage.StoveMarkerPoint);
            await WaitAtAsync(_stage.Stove, config.FryPrompt, cancellationToken);

            player.Hands.PutInto(pan.BowlPoint);
            await EnterCloseUpAsync(pan.View, cancellationToken);
            player.SetCursor(PlayerCursor.Dot);
            await _frying.PlayAsync(player.Camera.Camera, isFirstTime, cancellationToken);
        }

        // Мама читает записку на столе. Пока листок у неё перед глазами, она стоит на месте.
        private async UniTask ReadNoteAsync(PancakeConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            KitchenNote note = _stage.Note;

            _hud.ShowTask(config.NoteTask, note.MarkerPoint);
            await note.Interaction.WaitAsync(config.ReadNotePrompt, cancellationToken);
            _hud.HideTaskTarget();

            player.SetMovementEnabled(false);
            player.SetLookEnabled(false);
            await note.BringToAsync(player.Camera.Camera.transform, cancellationToken);

            player.SetFocus(note.Interaction);
            await note.Interaction.WaitAsync(config.PutNotePrompt, cancellationToken);
            player.SetFocus(null);

            await note.PutBackAsync(cancellationToken);
            player.SetLookEnabled(true);
            player.SetMovementEnabled(true);
        }

        private async UniTask SendDaughterToDoorAsync(CancellationToken cancellationToken)
        {
            _daughter.SetPose(DaughterPose.Standing);
            await _daughter.StepToAsync(_stage.SofaApproach.position, cancellationToken);
            await _daughter.RunToAsync(_stage.DaughterPoint.position, cancellationToken);
            await _daughter.TurnToAsync(_stage.DaughterPoint.forward, cancellationToken);
        }

        private async UniTask GoToDoorAsync(PancakeConfig config, CancellationToken cancellationToken)
        {
            _hud.ShowTask(config.OrderTask, _stage.EntranceMarkerPoint);
            await _stage.EntranceZone.WaitForPlayerAsync(cancellationToken);
            _hud.HideTaskTarget();
        }

        // Включённый коллайдер закрывал бы предметы от мыши и мешал маме, поэтому точка включена, только пока ждёт.
        private async UniTask WaitAtAsync(InteractionPoint point, string prompt, CancellationToken cancellationToken)
        {
            point.gameObject.SetActive(true);
            await point.WaitAsync(prompt, cancellationToken);
            point.gameObject.SetActive(false);
            _hud.HideTaskTarget();
        }

        private UniTask EnterCloseUpAsync(Transform view, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(false);
            player.SetCloseUp(true);

            return player.Camera.MoveToAsync(view, cancellationToken);
        }

        private async UniTask LeaveCloseUpAsync(CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetCursor(PlayerCursor.Locked);
            await player.Camera.ReturnAsync(cancellationToken);
            player.SetCloseUp(false);
            player.SetControlEnabled(true);
        }
    }
}
