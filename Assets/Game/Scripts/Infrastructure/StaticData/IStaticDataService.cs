using Game.Scripts.AppleCutting;
using Game.Scripts.Dialogues;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Tutorial;

namespace Game.Scripts.Infrastructure.StaticData
{
    public interface IStaticDataService
    {
        StartSceneConfig StartScene { get; }
        PlayerConfig Player { get; }
        DialogueConfig Dialogue { get; }
        HideAndSeekConfig HideAndSeek { get; }
        AppleConfig Apple { get; }
        TutorialConfig Tutorial { get; }

        void Load();
    }
}
