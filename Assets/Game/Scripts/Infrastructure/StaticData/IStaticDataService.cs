using Game.Scripts.AppleCutting;
using Game.Scripts.Dialogues;
using Game.Scripts.HideAndSeek;

namespace Game.Scripts.Infrastructure.StaticData
{
    public interface IStaticDataService
    {
        StartSceneConfig StartScene { get; }
        PlayerConfig Player { get; }
        DialogueConfig Dialogue { get; }
        HideAndSeekConfig HideAndSeek { get; }
        AppleConfig Apple { get; }

        void Load();
    }
}
