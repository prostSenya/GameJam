namespace Game.Scripts.Interaction
{
    // Реализуется рядом с IInteractable, если у предмета можно «Задуматься».
    public interface IThinkable
    {
        bool CanThink { get; }

        void Think();
    }
}
