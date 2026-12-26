using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class GameHud : MonoBehaviour, IGameHud
    {
        private const string InteractKey = "E";

        [SerializeField] private GameObject _crosshair;
        [SerializeField] private GameObject _prompt;
        [SerializeField] private TMP_Text _promptText;
        [SerializeField] private GameObject _task;
        [SerializeField] private GameObject _taskHeading;
        [SerializeField] private TMP_Text _taskTitleText;
        [SerializeField] private TMP_Text _taskText;
        [SerializeField] private GameObject _subtitle;
        [SerializeField] private GameObject _speakerHeading;
        [SerializeField] private TMP_Text _speakerText;
        [SerializeField] private TMP_Text _subtitleText;

        public void SetCrosshairVisible(bool isVisible)
        {
            SetVisible(_crosshair, isVisible);
        }

        public void ShowPrompt(string text)
        {
            _promptText.text = $"{InteractKey} — {text}";
            SetVisible(_prompt, true);
        }

        public void HidePrompt()
        {
            SetVisible(_prompt, false);
        }

        public void ShowTask(string text, string title = null)
        {
            _taskTitleText.text = title;
            SetVisible(_taskHeading, !string.IsNullOrWhiteSpace(title));
            _taskText.text = text;
            SetVisible(_task, true);
        }

        public void HideTask()
        {
            SetVisible(_task, false);
        }

        public void ShowSubtitle(string speaker, string text)
        {
            _speakerText.text = speaker;
            SetVisible(_speakerHeading, !string.IsNullOrWhiteSpace(speaker));
            _subtitleText.text = text;
            SetVisible(_subtitle, true);
        }

        public void HideSubtitle()
        {
            SetVisible(_subtitle, false);
        }

        private static void SetVisible(GameObject element, bool isVisible)
        {
            // При выходе из игры интерфейс может быть уничтожен раньше мамы, которая его скрывает.
            if (element != null)
            {
                element.SetActive(isVisible);
            }
        }
    }
}
