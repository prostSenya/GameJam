namespace Game.Scripts.Infrastructure.StaticData
{
    public interface IStaticDataService
    {
        StartSceneConfig StartScene { get; }
        PlayerConfig Player { get; }

        void Load();
    }
}
