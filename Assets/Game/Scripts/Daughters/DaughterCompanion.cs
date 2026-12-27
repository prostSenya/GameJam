using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Daughters
{
    // Создаёт дочку рядом с мамой и ведёт её за мамой, пока сцена не выгружена.
    public class DaughterCompanion : IAsyncStartable
    {
        private readonly IObjectResolver _resolver;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;

        public DaughterCompanion(IObjectResolver resolver, IStaticDataService staticData, IPlayerProvider playerProvider)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            DaughterConfig config = _staticData.Daughter;
            PlayerCharacter player = _playerProvider.Player;
            Transform mom = player.transform;

            Vector3 position = mom.position + mom.right * config.CompanionDistance;
            Daughter daughter = _resolver.Instantiate(config.Prefab, position, mom.rotation);

            try
            {
                await daughter.WalkBesideAsync(player, config.CompanionDistance, cancellation);
            }
            catch (OperationCanceledException)
            {
                // Сцена выгружена. VContainer записал бы это в консоль как ошибку.
            }
        }
    }
}
