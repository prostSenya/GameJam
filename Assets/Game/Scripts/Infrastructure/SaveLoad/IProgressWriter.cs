namespace Game.Scripts.Infrastructure.SaveLoad
{
    public interface IProgressWriter : IProgressReader
    {
        void WriteProgress(PlayerProgress progress);
    }
}
