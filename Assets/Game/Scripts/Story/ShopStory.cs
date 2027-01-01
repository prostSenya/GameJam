using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Chocolate;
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
        private readonly ChocolateShopEpisode _chocolate;
        private readonly StreetExitEpisode _exit;
        private readonly StoryProgress _progress;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;

        public ShopStory(DaughterFactory daughterFactory, OrderEpisode order, ClawGameEpisode clawGame,
            ReturnHomeEpisode returnHome, ChocolateShopEpisode chocolate, StreetExitEpisode exit, StoryProgress progress,
            IStaticDataService staticData, IPlayerProvider playerProvider, IGameHud hud)
        {
            _daughterFactory = daughterFactory ?? throw new ArgumentNullException(nameof(daughterFactory));
            _order = order ?? throw new ArgumentNullException(nameof(order));
            _clawGame = clawGame ?? throw new ArgumentNullException(nameof(clawGame));
            _returnHome = returnHome ?? throw new ArgumentNullException(nameof(returnHome));
            _chocolate = chocolate ?? throw new ArgumentNullException(nameof(chocolate));
            _exit = exit ?? throw new ArgumentNullException(nameof(exit));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                if (_progress.IsLeftForChocolate)
                {
                    await PlayEveningAsync(cancellation);
                }
                else
                {
                    await PlayDayAsync(cancellation);
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена. VContainer записал бы это в консоль как ошибку.
            }
        }

        private async UniTask PlayDayAsync(CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;
            Daughter daughter = _daughterFactory.CreateBeside(player);

            _hud.ShowChapter(_staticData.Shop.ChapterTitle);

            // Дочка идёт рядом и во время эпизодов, и после них.
            await UniTask.WhenAll(
                daughter.WalkBesideAsync(player, _staticData.Daughter.CompanionDistance, cancellationToken),
                PlayEpisodesAsync(daughter, cancellationToken));
        }

        // Мама одна пришла за шоколадом.
        private async UniTask PlayEveningAsync(CancellationToken cancellationToken)
        {
            await _chocolate.PlayAsync(cancellationToken);
            await _exit.PlayAsync(cancellationToken);
        }

        private async UniTask PlayEpisodesAsync(Daughter daughter, CancellationToken cancellationToken)
        {
            await _order.PlayAsync(cancellationToken);
            await _clawGame.PlayAsync(daughter, cancellationToken);
            await _returnHome.PlayAsync(cancellationToken);
        }
    }
}
