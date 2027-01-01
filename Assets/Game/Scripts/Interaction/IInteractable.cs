namespace Game.Scripts.Interaction
{
    // Реализуется компонентом на объекте с коллайдером или на его родителе.
    public interface IInteractable
    {
        bool CanInteract { get; }
        string Prompt { get; }

        void Interact();
    }
}
