using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Daughters;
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
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;

        public StreetStory(DaughterFactory daughterFactory, StairsEpisode stairs, ShopEntranceEpisode shopEntrance,
            IStaticDataService staticData, IPlayerProvider playerProvider, IGameHud hud)
        {
            _daughterFactory = daughterFactory ?? throw new ArgumentNullException(nameof(daughterFactory));
            _stairs = stairs ?? throw new ArgumentNullException(nameof(stairs));
            _shopEntrance = shopEntrance ?? throw new ArgumentNullException(nameof(shopEntrance));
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
                WalkTogether(daughter, player, cancellation);
                await _stairs.PlayAsync(daughter, cancellation);

                WalkTogether(daughter, player, cancellation);
                await _stairs.PlayAftermathAsync(cancellation);
                await _shopEntrance.PlayAsync(cancellation);
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена. VContainer записал бы это в консоль как ошибку.
            }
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
