namespace Game.Scripts.UI
{
    public interface IGameHud
    {
        void SetCrosshairVisible(bool isVisible);

        /// <summary>Такая же точка, как прицел, но следует за мышью.</summary>
        void SetPointerVisible(bool isVisible);

        /// <summary>Действие по E.</summary>
        void ShowPrompt(string text);
        void HidePrompt();

        /// <summary>«Задуматься» по Q. Может стоять рядом с действием по E.</summary>
        void ShowThinkPrompt();
        void HideThinkPrompt();

        /// <summary>Подсказка по управлению, не связанная с предметом.</summary>
        void ShowHint(string text);
        void HideHint();

        /// <summary>Титульник главы над задачей. Остаётся на экране, даже когда задачи нет.</summary>
        void ShowChapter(string title);
        void HideChapter();

        void ShowTask(string text);
        void HideTask();
        void ShowSubtitle(string speaker, string text);
        void HideSubtitle();
    }
}
