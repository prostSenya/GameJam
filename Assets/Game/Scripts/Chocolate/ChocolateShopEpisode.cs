using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Chocolate
{
    // Мама вечером заходит в магазин и берёт шоколад с прилавка.
    public class ChocolateShopEpisode
    {
        private readonly ChocolateShopStage _stage;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly StoryProgress _progress;

        public ChocolateShopEpisode(ChocolateShopStage stage, IStaticDataService staticData, IPlayerProvider playerProvider,
            IGameHud hud, IScreenFade screenFade, StoryProgress progress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            ChocolateConfig config = _staticData.Chocolate;
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            player.SetControlEnabled(false);
            player.SetLookEnabled(false);

            // ShopLighting включает дневной свет в Start, поэтому вечер ставим после него.
            await UniTask.NextFrame(cancellationToken);
            _stage.ShowEvening();

            await _screenFade.FadeInAsync(config.FadeInDuration, cancellationToken);
            player.SetLookEnabled(true);
            player.SetControlEnabled(true);

            _hud.ShowChapter(config.RoadChapterTitle);
            _hud.ShowTask(config.BuyTask, _stage.MarkerPoint);
            await _stage.Interaction.WaitAsync(config.TakePrompt, cancellationToken);
            _hud.HideTask();

            UniTask taking = player.Hands.TakeAsync(_stage.Chocolate, config.TakeDuration, cancellationToken);

            // Плитка уже в руках, её коллайдер на прилавке больше не нужен.
            _stage.Interaction.gameObject.SetActive(false);
            await taking;

            _progress.IsChocolateBought = true;
            _hud.ShowTask(_staticData.Evening.ReturnHomeTask, _stage.DoorMarkerPoint);
        }
    }
}
