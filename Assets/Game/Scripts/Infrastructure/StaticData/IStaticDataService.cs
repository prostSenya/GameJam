using Game.Scripts.AppleCutting;
using Game.Scripts.Audio;
using Game.Scripts.Chocolate;
using Game.Scripts.ClawGame;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Evening;
using Game.Scripts.Finale;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Pancakes;
using Game.Scripts.RabbitPaw;
using Game.Scripts.Shop;
using Game.Scripts.Stairs;
using Game.Scripts.Tutorial;

namespace Game.Scripts.Infrastructure.StaticData
{
    public interface IStaticDataService
    {
        StartSceneConfig StartScene { get; }
        PlayerConfig Player { get; }
        DaughterConfig Daughter { get; }
        DialogueConfig Dialogue { get; }
        HideAndSeekConfig HideAndSeek { get; }
        AppleConfig Apple { get; }
        PancakeConfig Pancake { get; }
        TutorialConfig Tutorial { get; }
        StairsConfig Stairs { get; }
        ShopConfig Shop { get; }
        ClawGameConfig ClawGame { get; }
        EveningConfig Evening { get; }
        RabbitPawConfig RabbitPaw { get; }
        ChocolateConfig Chocolate { get; }
        FinaleConfig Finale { get; }
        ObjectiveSoundConfig ObjectiveSounds { get; }

        void Load();
    }
}
