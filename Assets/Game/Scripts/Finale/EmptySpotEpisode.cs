using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Choices;
using Game.Scripts.Dialogues;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;

namespace Game.Scripts.Finale
{
    // Укрытие, в котором днём нашлась дочка. Теперь там пусто, и на знакомую уловку никто не отвечает.
    public class EmptySpotEpisode
    {
        private readonly HideAndSeekStage _stage;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IThinkingService _thinking;
        private readonly IPlayerProvider _playerProvider;
        private readonly StoryProgress _progress;

        public EmptySpotEpisode(HideAndSeekStage stage, IStaticDataService staticData, IDialogueService dialogues,
            IThinkingService thinking, IPlayerProvider playerProvider, StoryProgress progress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _thinking = thinking ?? throw new ArgumentNullException(nameof(thinking));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        /// <summary>Укрытие доступно, пока поиск не отменят.</summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            HidingSpot spot = FindSpot();

            // Повторить уловку можно, только если днём дочка на неё ответила.
            spot.StartSearch(_progress.IsTrickAnswered);

            try
            {
                while (!await TryCheckAsync(spot, cancellationToken))
                {
                }
            }
            finally
            {
                spot.StopSearch();
            }
        }

        // Возвращает true, когда мама заглянула в укрытие.
        private async UniTask<bool> TryCheckAsync(HidingSpot spot, CancellationToken cancellationToken)
        {
            HideAndSeekConfig config = _staticData.HideAndSeek;
            PlayerCharacter player = _playerProvider.Player;
            bool isThinking = await WaitForActionAsync(spot, cancellationToken);

            await _dialogues.WaitForSilenceAsync(cancellationToken);

            if (isThinking)
            {
                spot.StartSearch(false);

                ChoiceOption choice = await _thinking.ThinkAsync(config.ThinkDialogue, config.LookChoice,
                    config.PlayAlongChoice, cancellationToken);

                if (choice == ChoiceOption.Second)
                {
                    await _dialogues.PlayAsync(config.PlayAlongDialogue, cancellationToken);

                    return false;
                }
            }

            player.SetControlEnabled(false);
            await spot.RevealAsync(player, cancellationToken);
            player.SetControlEnabled(true);
            await _dialogues.PlayAsync(config.EmptyDialogue, cancellationToken);

            return true;
        }

        private HidingSpot FindSpot()
        {
            foreach (HidingSpot spot in _stage.Spots)
            {
                if (spot.Place == _progress.DaughterFoundAt)
                {
                    return spot;
                }
            }

            return _stage.DaughterSpot;
        }

        // Возвращает true, если игрок решил задуматься.
        private static async UniTask<bool> WaitForActionAsync(HidingSpot spot, CancellationToken cancellationToken)
        {
            var action = new UniTaskCompletionSource<bool>();

            void OnChecked(HidingSpot _)
            {
                action.TrySetResult(false);
            }

            void OnConsidered(HidingSpot _)
            {
                action.TrySetResult(true);
            }

            spot.Checked += OnChecked;
            spot.Considered += OnConsidered;

            try
            {
                return await action.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                spot.Checked -= OnChecked;
                spot.Considered -= OnConsidered;
            }
        }
    }
}
