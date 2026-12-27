using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.ClawGame;
using Game.Scripts.Daughters;
using Game.Scripts.Evening;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Shop;
using Game.Scripts.UI;
using VContainer.Unity;

namespace Game.Scripts.Story
{
    // Порядок событий в магазине. Останавливается вместе со сценой.
    public class ShopStory : IAsyncStartable
    {
        private readonly DaughterFactory _daughterFactory;
        private readonly OrderEpisode _order;
        private readonly ClawGameEpisode _clawGame;
        private readonly ReturnHomeEpisode _returnHome;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;

        public ShopStory(DaughterFactory daughterFactory, OrderEpisode order, ClawGameEpisode clawGame,
            ReturnHomeEpisode returnHome, IStaticDataService staticData, IPlayerProvider playerProvider,
            IGameHud hud)
        {
            _daughterFactory = daughterFactory ?? throw new ArgumentNullException(nameof(daughterFactory));
            _order = order ?? throw new ArgumentNullException(nameof(order));
            _clawGame = clawGame ?? throw new ArgumentNullException(nameof(clawGame));
            _returnHome = returnHome ?? throw new ArgumentNullException(nameof(returnHome));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            PlayerCharacter player = _playerProvider.Player;
            Daughter daughter = _daughterFactory.CreateBeside(player);

            _hud.ShowChapter(_staticData.Shop.ChapterTitle);

            try
            {
                // Дочка идёт рядом и во время эпизодов, и после них.
                await UniTask.WhenAll(
                    daughter.WalkBesideAsync(player, _staticData.Daughter.CompanionDistance, cancellation),
                    PlayEpisodesAsync(daughter, cancellation));
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена. VContainer записал бы это в консоль как ошибку.
            }
        }

        private async UniTask PlayEpisodesAsync(Daughter daughter, CancellationToken cancellationToken)
        {
            await _order.PlayAsync(cancellationToken);
            await _clawGame.PlayAsync(daughter, cancellationToken);
            await _returnHome.PlayAsync(cancellationToken);
        }
    }
}
