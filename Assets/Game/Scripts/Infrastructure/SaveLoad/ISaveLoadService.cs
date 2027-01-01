namespace Game.Scripts.Infrastructure.SaveLoad
{
    public interface ISaveLoadService
    {
        void Register(IProgressReader reader);
        void Unregister(IProgressReader reader);
        void Save();
        void Load();
    }
}
