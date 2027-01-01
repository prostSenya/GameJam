using System;
using Game.Scripts.Infrastructure.StaticData;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Player
{
    public class PlayerFactory : IPlayerFactory, IPlayerProvider
    {
        private readonly IObjectResolver _resolver;
        private readonly IStaticDataService _staticData;

        public PlayerCharacter Player { get; private set; }

        public PlayerFactory(IObjectResolver resolver, IStaticDataService staticData)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
        }

        public PlayerCharacter Create(Vector3 position, Quaternion rotation)
        {
            Player = _resolver.Instantiate(_staticData.Player.Prefab, position, rotation);

            return Player;
        }
    }
}
