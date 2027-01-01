using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class GameHud : MonoBehaviour, IGameHud
    {
        private const string InteractPrefix = "[E] ";
        private const string ThinkPrompt = "[Q] Задуматься";

        [SerializeField] private GameObject _crosshair;
        [SerializeField] private GameObject _pointer;
        [SerializeField] private GameObject _prompt;
        [SerializeField] private TMP_Text _promptText;
        [SerializeField] private GameObject _thinkPrompt;
        [SerializeField] private TMP_Text _thinkPromptText;
        [SerializeField] private GameObject _hint;
        [SerializeField] private TMP_Text _hintText;
        [SerializeField, Tooltip("Левый верхний угол: титульник главы и задача под ним.")] private GameObject _objectivePanel;
        [SerializeField] private GameObject _chapter;
        [SerializeField] private TMP_Text _chapterText;
        [SerializeField] private GameObject _task;
        [SerializeField] private TMP_Text _taskText;
        [SerializeField] private BubbleEffect _taskBubble;
        [SerializeField] private TaskMarker _taskMarker;
        [SerializeField] private GameObject _subtitle;
        [SerializeField] private GameObject _speakerHeading;
        [SerializeField] private TMP_Text _speakerText;
        [SerializeField] private TMP_Text _subtitleText;

        public bool IsPointerVisible => _pointer.activeSelf;

        public void SetCrosshairVisible(bool isVisible)
        {
            SetVisible(_crosshair, isVisible);
        }

        public void SetPointerVisible(bool isVisible)
        {
            SetVisible(_pointer, isVisible);
        }

        public void ShowPrompt(string text)
        {
            _promptText.text = InteractPrefix + text;
            SetVisible(_prompt, true);
        }

        public void HidePrompt()
        {
            SetVisible(_prompt, false);
        }

        public void ShowThinkPrompt()
        {
            _thinkPromptText.text = ThinkPrompt;
            SetVisible(_thinkPrompt, true);
        }

        public void HideThinkPrompt()
        {
            SetVisible(_thinkPrompt, false);
        }

        public void ShowHint(string text)
        {
            _hintText.text = text;
            SetVisible(_hint, true);
        }

        public void HideHint()
        {
            SetVisible(_hint, false);
        }

        public void ShowChapter(string title)
        {
            _chapterText.text = title;
            SetVisible(_chapter, true);
            UpdateObjectivePanel();
        }

        public void HideChapter()
        {
            SetVisible(_chapter, false);
            UpdateObjectivePanel();
        }

        public void ShowTask(string text, Transform target = null)
        {
            _taskText.text = text;
            SetVisible(_task, true);
            UpdateObjectivePanel();
            _taskBubble.Play();

            if (target != null)
            {
                _taskMarker.Show(target);
            }
            else
            {
                HideTaskTarget();
            }
        }

        public void HideTaskTarget()
        {
            // При выходе из игры интерфейс может быть уничтожен раньше сценария.
            if (_taskMarker != null)
            {
                _taskMarker.Hide();
            }
        }

        public void HideTask()
        {
            HideTaskTarget();
            SetVisible(_task, false);
            UpdateObjectivePanel();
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

        private void UpdateObjectivePanel()
        {
            SetVisible(_objectivePanel, _chapter.activeSelf || _task.activeSelf);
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
