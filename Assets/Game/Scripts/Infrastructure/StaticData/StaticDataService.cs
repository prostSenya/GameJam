using System;
using Game.Scripts.AppleCutting;
using Game.Scripts.Dialogues;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Infrastructure.AssetManagement;
using Game.Scripts.Tutorial;

namespace Game.Scripts.Infrastructure.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string StartScenePath = "StaticData/StartSceneConfig";
        private const string PlayerPath = "StaticData/PlayerConfig";
        private const string DialoguePath = "StaticData/DialogueConfig";
        private const string HideAndSeekPath = "StaticData/HideAndSeekConfig";
        private const string ApplePath = "StaticData/AppleConfig";
        private const string TutorialPath = "StaticData/TutorialConfig";

        private readonly IAssetProvider _assetProvider;

        public StartSceneConfig StartScene { get; private set; }
        public PlayerConfig Player { get; private set; }
        public DialogueConfig Dialogue { get; private set; }
        public HideAndSeekConfig HideAndSeek { get; private set; }
        public AppleConfig Apple { get; private set; }
        public TutorialConfig Tutorial { get; private set; }

        public StaticDataService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider ?? throw new ArgumentNullException(nameof(assetProvider));
        }

        public void Load()
        {
            StartScene = _assetProvider.Load<StartSceneConfig>(StartScenePath);
            Player = _assetProvider.Load<PlayerConfig>(PlayerPath);
            Dialogue = _assetProvider.Load<DialogueConfig>(DialoguePath);
            HideAndSeek = _assetProvider.Load<HideAndSeekConfig>(HideAndSeekPath);
            Apple = _assetProvider.Load<AppleConfig>(ApplePath);
            Tutorial = _assetProvider.Load<TutorialConfig>(TutorialPath);
        }
    }
}
