using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using Game.Scripts.UI;

namespace Game.Scripts.Evening
{
    // Дом в сумерках: дочка с зайцем смотрит мультики, мама собирается вынести мусор.
    public class EveningEpisode
    {
        private readonly EveningStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;

        public EveningEpisode(EveningStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogues, IPlayerProvider playerProvider, IGameHud hud, IScreenFade screenFade)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        /// <summary>Показывает дом. Мама ходит, как только экран осветлился.</summary>
        public UniTask StartAsync(CancellationToken cancellationToken)
        {
            return ShowHomeAsync(true, SeatDaughter, cancellationToken);
        }

        /// <summary>Мама вернулась с улицы и стоит в прихожей.</summary>
        /// <param name="prepare">Готовит следующий эпизод, пока экран чёрный.</param>
        public UniTask ReturnFromTrashAsync(Action prepare, CancellationToken cancellationToken)
        {
            _playerProvider.Player.Teleport(_stage.EntrancePoint);

            return ShowHomeAsync(false, prepare, cancellationToken);
        }

        /// <summary>Мама берёт мешок и переговаривается с дочкой. До конца разговора дверь ещё заперта.</summary>
        public async UniTask TakeTrashAsync(CancellationToken cancellationToken)
        {
            EveningConfig config = _staticData.Evening;
            InteractionPoint trash = _stage.Trash;

            _hud.ShowChapter(config.TrashChapterTitle);
            _hud.ShowTask(config.TrashTask, _stage.TrashMarkerPoint);
            await trash.WaitAsync(config.TakeTrashPrompt, cancellationToken);
            _hud.HideTaskTarget();

            UniTask taking = _playerProvider.Player.Hands.TakeAsync(_stage.TrashBag, config.TakeTrashDuration, cancellationToken);

            // Мешок уже в руках, его коллайдер на полу больше не нужен.
            trash.gameObject.SetActive(false);
            await UniTask.WhenAll(taking, _dialogues.PlayAsync(config.TrashDialogue, cancellationToken));
            _hud.ShowTask(config.TrashTask, _stage.EntranceMarkerPoint);
        }

        private async UniTask ShowHomeAsync(bool hasTrash, Action prepare, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            player.SetControlEnabled(false);
            player.SetLookEnabled(false);

            // HomeLighting включает дневной свет в Start, поэтому сумерки ставим после него.
            await UniTask.NextFrame(cancellationToken);
            _stage.ShowEvening(hasTrash);

            prepare();

            await _screenFade.FadeInAsync(_staticData.Evening.FadeInDuration, cancellationToken);
            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        // Дочка с зайцем смотрит мультики.
        private void SeatDaughter()
        {
            _daughter.Place(_stage.SofaSeat);
            _daughter.SetPose(DaughterPose.Sitting);
            _daughter.SetCarrying(true);
        }
    }
}
