namespace Game.Scripts.Player
{
    public interface IPlayerProvider
    {
        /// <summary>Мама в текущей сцене. До её создания — null.</summary>
        PlayerCharacter Player { get; }
    }
}
