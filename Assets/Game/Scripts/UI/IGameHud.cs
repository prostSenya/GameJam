using UnityEngine;

namespace Game.Scripts.UI
{
    public interface IGameHud
    {
        void SetCrosshairVisible(bool isVisible);

        bool IsPointerVisible { get; }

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

        /// <param name="target">Над этой точкой висит звёздочка-ориентир. Null — ориентира нет.</param>
        void ShowTask(string text, Transform target = null);

        /// <summary>Убирает ориентир, когда мама уже пришла. Задача остаётся.</summary>
        void HideTaskTarget();
        void HideTask();
        void ShowSubtitle(string speaker, string text);
        void HideSubtitle();
    }
}
