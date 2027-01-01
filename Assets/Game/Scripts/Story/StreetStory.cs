using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Chocolate;
using Game.Scripts.Daughters;
using Game.Scripts.Evening;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Shop;
using Game.Scripts.Stairs;
using Game.Scripts.UI;
using VContainer.Unity;

namespace Game.Scripts.Story
{
    // Порядок событий на улице. Останавливается вместе со сценой.
    public class StreetStory : IAsyncStartable
    {
        private readonly DaughterFactory _daughterFactory;
        private readonly StairsEpisode _stairs;
        private readonly ShopEntranceEpisode _shopEntrance;
        private readonly SlipEpisode _slip;
        private readonly TrashEpisode _trash;
        private readonly ChocolateRoadEpisode _chocolateRoad;
        private readonly StoryProgress _progress;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;

        public StreetStory(DaughterFactory daughterFactory, StairsEpisode stairs, ShopEntranceEpisode shopEntrance,
            SlipEpisode slip, TrashEpisode trash, ChocolateRoadEpisode chocolateRoad, StoryProgress progress,
            IStaticDataService staticData, IPlayerProvider playerProvider, IGameHud hud, IScreenFade screenFade)
        {
            _daughterFactory = daughterFactory ?? throw new ArgumentNullException(nameof(daughterFactory));
            _stairs = stairs ?? throw new ArgumentNullException(nameof(stairs));
            _shopEntrance = shopEntrance ?? throw new ArgumentNullException(nameof(shopEntrance));
            _slip = slip ?? throw new ArgumentNullException(nameof(slip));
            _trash = trash ?? throw new ArgumentNullException(nameof(trash));
            _chocolateRoad = chocolateRoad ?? throw new ArgumentNullException(nameof(chocolateRoad));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                if (_progress.IsChocolateBought)
                {
                    await _chocolateRoad.ReturnHomeAsync(cancellation);
                }
                else if (_progress.IsLeftForChocolate)
                {
                    await _chocolateRoad.GoToShopAsync(cancellation);
                }
                else if (_progress.IsRabbitWon)
                {
                    await PlayDuskAsync(cancellation);
                }
                else
                {
                    await PlayDayAsync(cancellation);
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена посреди эпизода. VContainer записал бы это в консоль как ошибку.
                // Интерфейс живёт дольше сцены, поэтому чёрный экран нужно снять.
                _screenFade.SetBlack(false);
            }
        }

        // Мама с дочкой идут в магазин.
        private async UniTask PlayDayAsync(CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            Daughter daughter = _daughterFactory.CreateBeside(player);

            _hud.ShowChapter(_staticData.Shop.ChapterTitle);

            WalkTogether(daughter, player, cancellationToken);
            await _stairs.PlayAsync(daughter, cancellationToken);

            WalkTogether(daughter, player, cancellationToken);
            await _stairs.PlayAftermathAsync(cancellationToken);
            await _shopEntrance.PlayAsync(cancellationToken);
        }

        // Мама одна выносит мусор. Реплика после скольжения звучит уже на ходу.
        private async UniTask PlayDuskAsync(CancellationToken cancellationToken)
        {
            await _trash.StartAsync(cancellationToken);
            await _slip.PlayAsync(cancellationToken);
            await UniTask.WhenAll(
                _slip.PlayAftermathAsync(cancellationToken),
                _trash.ThrowAwayAsync(cancellationToken));
            await _trash.ReturnHomeAsync(cancellationToken);
        }

        // Дочка идёт рядом, пока эпизод не займёт её другим движением.
        private void WalkTogether(Daughter daughter, PlayerCharacter player, CancellationToken cancellationToken)
        {
            daughter.WalkBesideAsync(player, _staticData.Daughter.CompanionDistance, cancellationToken)
                .SuppressCancellationThrow()
                .Forget();
        }
    }
}
