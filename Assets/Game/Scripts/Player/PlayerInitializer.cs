using System;
using VContainer.Unity;

namespace Game.Scripts.Player
{
    public class PlayerInitializer : IStartable
    {
        private readonly IPlayerFactory _playerFactory;
        private readonly PlayerSpawnPoint _spawnPoint;

        public PlayerInitializer(IPlayerFactory playerFactory, PlayerSpawnPoint spawnPoint)
        {
            _playerFactory = playerFactory ?? throw new ArgumentNullException(nameof(playerFactory));
            _spawnPoint = spawnPoint != null ? spawnPoint : throw new ArgumentNullException(nameof(spawnPoint));
        }

        public void Start()
        {
            PlayerCharacter player = _playerFactory.Create(_spawnPoint.Position, _spawnPoint.Rotation);

            player.Hands.SetPostProcessing(_spawnPoint.HasPostProcessing);
        }
    }
}
