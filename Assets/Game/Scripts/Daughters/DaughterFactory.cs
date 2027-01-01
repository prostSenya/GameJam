using System;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Daughters
{
    public class DaughterFactory
    {
        private readonly IObjectResolver _resolver;
        private readonly IStaticDataService _staticData;

        public DaughterFactory(IObjectResolver resolver, IStaticDataService staticData)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
        }

        public Daughter CreateBeside(PlayerCharacter player)
        {
            DaughterConfig config = _staticData.Daughter;
            Transform mom = player.transform;

            return _resolver.Instantiate(config.Prefab, mom.position + mom.right * config.CompanionDistance, mom.rotation);
        }
    }
}
