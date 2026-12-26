namespace Game.Scripts.UI
{
    public interface IGameHud
    {
        void SetCrosshairVisible(bool isVisible);
        void ShowPrompt(string text);
        void HidePrompt();
        void ShowTask(string text);
        void HideTask();
        void ShowSubtitle(string speaker, string text);
        void HideSubtitle();
    }
}
