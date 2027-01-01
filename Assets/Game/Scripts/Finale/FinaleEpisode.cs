using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.ClawGame;
using Game.Scripts.Common;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Finale
{
    // Мама вернулась с шоколадом и ищет дочку в изменившейся квартире.
    public class FinaleEpisode
    {
        private readonly FinaleStage _stage;
        private readonly EmptySpotEpisode _emptySpot;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly StoryProgress _progress;

        public FinaleEpisode(FinaleStage stage, EmptySpotEpisode emptySpot, IStaticDataService staticData,
            IDialogueService dialogues, IPlayerProvider playerProvider, IGameHud hud, IScreenFade screenFade,
            StoryProgress progress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _emptySpot = emptySpot ?? throw new ArgumentNullException(nameof(emptySpot));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        /// <summary>Заканчивается на чёрном экране, дальше титры.</summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            FinaleConfig config = _staticData.Finale;

            await EnterAsync(config, cancellationToken);
            await SearchAsync(config, cancellationToken);
            await TouchEarAsync(config, cancellationToken);
            await ReachOutAsync(config, cancellationToken);
        }

        private async UniTask EnterAsync(FinaleConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            SetPlayerEnabled(false);
            player.Teleport(_stage.EntrancePoint);

            // HomeLighting включает дневной свет в Start, поэтому финальный ставим после него.
            await UniTask.NextFrame(cancellationToken);
            _stage.Show();
            _stage.Rabbit.ShowSeam(_progress.PawThread);
            player.Hands.SetPostProcessing(true);
            player.Hands.Take(_stage.Chocolate);

            await _screenFade.FadeInAsync(config.FadeInDuration, cancellationToken);
            _hud.ShowChapter(config.ChapterTitle);
            SetPlayerEnabled(true);
        }

        private async UniTask SearchAsync(FinaleConfig config, CancellationToken cancellationToken)
        {
            await _dialogues.PlayAsync(config.ArrivalDialogue, cancellationToken);
            _hud.ShowTask(_staticData.HideAndSeek.FindTask);

            using var searching = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            _emptySpot.PlayAsync(searching.Token).SuppressCancellationThrow().Forget();

            await MeetStrangersAsync(config, cancellationToken);
            await _stage.BedZone.WaitForPlayerAsync(cancellationToken);
            searching.Cancel();
        }

        // Люди не видят маму и не отвечают ей.
        private async UniTask MeetStrangersAsync(FinaleConfig config, CancellationToken cancellationToken)
        {
            await _stage.StrangersZone.WaitForPlayerAsync(cancellationToken);
            await _dialogues.WaitForSilenceAsync(cancellationToken);
            await _dialogues.PlayAsync(config.StrangersDialogue, cancellationToken);

            await _stage.KidsRoomZone.WaitForPlayerAsync(cancellationToken);
            await _dialogues.WaitForSilenceAsync(cancellationToken);
            await _dialogues.PlayAsync(config.WhereIsSheDialogue, cancellationToken);
        }

        private async UniTask TouchEarAsync(FinaleConfig config, CancellationToken cancellationToken)
        {
            ClawGameConfig clawGame = _staticData.ClawGame;
            PlayerCharacter player = _playerProvider.Player;

            await _stage.Rabbit.Ear.WaitAsync(clawGame.TouchEarPrompt, cancellationToken);

            // Дальше на экране остаётся только субтитр последней фразы.
            player.SetControlEnabled(false);
            player.SetCloseUp(true);
            _hud.HideTask();
            _hud.HideChapter();

            _stage.Rabbit.PlaySnow();
            await player.Camera.MoveToAsync(_stage.SeamView, cancellationToken);
            await WaitAsync(config.SeamDuration, cancellationToken);
        }

        // Мама протягивает шоколадку, дочь открывает глаза.
        private async UniTask ReachOutAsync(FinaleConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            await player.Camera.MoveToAsync(_stage.FaceView, cancellationToken);

            UniTask warming = _stage.WarmUpAsync(config.WarmDuration, cancellationToken);

            await ItemMotion.MoveAsync(player.Hands.Release(), _stage.ChocolatePoint, config.ReachDuration, cancellationToken);
            _stage.Daughter.OpenEyes();
            await UniTask.WhenAll(warming, _dialogues.PlayAsync(config.LastDialogue, cancellationToken));
            await WaitAsync(config.LastPause, cancellationToken);
            await _screenFade.FadeOutAsync(config.FadeOutDuration, cancellationToken);
        }

        private void SetPlayerEnabled(bool isEnabled)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(isEnabled);
            player.SetLookEnabled(isEnabled);
        }

        private static UniTask WaitAsync(float seconds, CancellationToken cancellationToken)
        {
            return UniTask.Delay(TimeSpan.FromSeconds(seconds), cancellationToken: cancellationToken);
        }
    }
}
