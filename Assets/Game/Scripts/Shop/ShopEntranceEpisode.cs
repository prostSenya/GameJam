using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Shop
{
    // Мама и дочка доходят до магазина. По E загружается сцена магазина.
    public class ShopEntranceEpisode
    {
        private readonly Entrance _entrance;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IGameStateMachine _stateMachine;

        public ShopEntranceEpisode(Entrance entrance, IStaticDataService staticData, IPlayerProvider playerProvider,
            IGameHud hud, IGameStateMachine stateMachine)
        {
            _entrance = entrance != null ? entrance : throw new ArgumentNullException(nameof(entrance));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            ShopConfig config = _staticData.Shop;
            PlayerCharacter player = _playerProvider.Player;

            _hud.ShowTask(config.GoToShopTask, _entrance.MarkerPoint);
            await _entrance.WaitForEnterAsync(player, config.EnterPrompt, cancellationToken);
            _hud.HideTask();

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _stateMachine.Enter<LoadSceneState, string>(SceneNames.Shop);
        }
    }
}
