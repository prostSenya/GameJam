using System;
using Game.Scripts.AppleCutting;
using Game.Scripts.Audio;
using Game.Scripts.Chocolate;
using Game.Scripts.ClawGame;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Evening;
using Game.Scripts.Finale;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Infrastructure.AssetManagement;
using Game.Scripts.Pancakes;
using Game.Scripts.RabbitPaw;
using Game.Scripts.Shop;
using Game.Scripts.Stairs;
using Game.Scripts.Tutorial;

namespace Game.Scripts.Infrastructure.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string StartScenePath = "StaticData/StartSceneConfig";
        private const string PlayerPath = "StaticData/PlayerConfig";
        private const string DaughterPath = "StaticData/DaughterConfig";
        private const string DialoguePath = "StaticData/DialogueConfig";
        private const string HideAndSeekPath = "StaticData/HideAndSeekConfig";
        private const string ApplePath = "StaticData/AppleConfig";
        private const string PancakePath = "StaticData/PancakeConfig";
        private const string TutorialPath = "StaticData/TutorialConfig";
        private const string StairsPath = "StaticData/StairsConfig";
        private const string ShopPath = "StaticData/ShopConfig";
        private const string ClawGamePath = "StaticData/ClawGameConfig";
        private const string EveningPath = "StaticData/EveningConfig";
        private const string RabbitPawPath = "StaticData/RabbitPawConfig";
        private const string ChocolatePath = "StaticData/ChocolateConfig";
        private const string FinalePath = "StaticData/FinaleConfig";
        private const string ObjectiveSoundsPath = "StaticData/ObjectiveSoundConfig";

        private readonly IAssetProvider _assetProvider;

        public StartSceneConfig StartScene { get; private set; }
        public PlayerConfig Player { get; private set; }
        public DaughterConfig Daughter { get; private set; }
        public DialogueConfig Dialogue { get; private set; }
        public HideAndSeekConfig HideAndSeek { get; private set; }
        public AppleConfig Apple { get; private set; }
        public PancakeConfig Pancake { get; private set; }
        public TutorialConfig Tutorial { get; private set; }
        public StairsConfig Stairs { get; private set; }
        public ShopConfig Shop { get; private set; }
        public ClawGameConfig ClawGame { get; private set; }
        public EveningConfig Evening { get; private set; }
        public RabbitPawConfig RabbitPaw { get; private set; }
        public ChocolateConfig Chocolate { get; private set; }
        public FinaleConfig Finale { get; private set; }
        public ObjectiveSoundConfig ObjectiveSounds { get; private set; }

        public StaticDataService(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider ?? throw new ArgumentNullException(nameof(assetProvider));
        }

        public void Load()
        {
            StartScene = _assetProvider.Load<StartSceneConfig>(StartScenePath);
            Player = _assetProvider.Load<PlayerConfig>(PlayerPath);
            Daughter = _assetProvider.Load<DaughterConfig>(DaughterPath);
            Dialogue = _assetProvider.Load<DialogueConfig>(DialoguePath);
            HideAndSeek = _assetProvider.Load<HideAndSeekConfig>(HideAndSeekPath);
            Apple = _assetProvider.Load<AppleConfig>(ApplePath);
            Pancake = _assetProvider.Load<PancakeConfig>(PancakePath);
            Tutorial = _assetProvider.Load<TutorialConfig>(TutorialPath);
            Stairs = _assetProvider.Load<StairsConfig>(StairsPath);
            Shop = _assetProvider.Load<ShopConfig>(ShopPath);
            ClawGame = _assetProvider.Load<ClawGameConfig>(ClawGamePath);
            Evening = _assetProvider.Load<EveningConfig>(EveningPath);
            RabbitPaw = _assetProvider.Load<RabbitPawConfig>(RabbitPawPath);
            Chocolate = _assetProvider.Load<ChocolateConfig>(ChocolatePath);
            Finale = _assetProvider.Load<FinaleConfig>(FinalePath);
            ObjectiveSounds = _assetProvider.Load<ObjectiveSoundConfig>(ObjectiveSoundsPath);
        }
    }
}
