using Game.Scripts.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class SceneLifetimeScope : LifetimeScope
    {
        [SerializeField, Tooltip("Если не указана, мама в сцене не создаётся.")]
        private PlayerSpawnPoint _playerSpawnPoint;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_playerSpawnPoint != null)
            {
                RegisterPlayer(builder);
            }
        }

        private void RegisterPlayer(IContainerBuilder builder)
        {
            builder.RegisterComponent(_playerSpawnPoint);
            builder.Register<IPlayerFactory, PlayerFactory>(Lifetime.Singleton);
            builder.RegisterEntryPoint<PlayerInitializer>();
        }
    }
}
