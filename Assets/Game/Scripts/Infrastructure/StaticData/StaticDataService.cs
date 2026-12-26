using System;
using Game.Scripts.Infrastructure.AssetManagement;

namespace Game.Scripts.Infrastructure.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string StartScenePath = "StaticData/StartSceneConfig";
        private const string PlayerPath = "StaticData/PlayerConfig";

        private readonly IAssetProvider _assetProvider;

        public StartSceneConfig StartScene { get; private set; }
        public PlayerConfig Player { get; private set; }

        public StaticDataService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider ?? throw new ArgumentNullException(nameof(assetProvider));
        }

        public void Load()
        {
            StartScene = _assetProvider.Load<StartSceneConfig>(StartScenePath);
            Player = _assetProvider.Load<PlayerConfig>(PlayerPath);
        }
    }
}
