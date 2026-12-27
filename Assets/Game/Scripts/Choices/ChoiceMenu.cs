using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Choices
{
    public class ChoiceMenu : MonoBehaviour, IChoiceMenu
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _firstButton;
        [SerializeField] private TMP_Text _firstText;
        [SerializeField] private Button _secondButton;
        [SerializeField] private TMP_Text _secondText;

        private UniTaskCompletionSource<ChoiceOption> _choice;

        private void Awake()
        {
            _firstButton.onClick.AddListener(OnFirstClicked);
            _secondButton.onClick.AddListener(OnSecondClicked);
        }

        private void OnDestroy()
        {
            _firstButton.onClick.RemoveListener(OnFirstClicked);
            _secondButton.onClick.RemoveListener(OnSecondClicked);
        }

        public async UniTask<ChoiceOption> ShowAsync(string first, string second, CancellationToken cancellationToken)
        {
            _firstText.text = first;
            _secondText.text = second;
            _choice = new UniTaskCompletionSource<ChoiceOption>();
            _panel.SetActive(true);

            try
            {
                return await _choice.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                _choice = null;

                // При выходе из игры меню может быть уничтожено раньше, чем отменится выбор.
                if (_panel != null)
                {
                    _panel.SetActive(false);
                }
            }
        }

        private void OnFirstClicked()
        {
            _choice?.TrySetResult(ChoiceOption.First);
        }

        private void OnSecondClicked()
        {
            _choice?.TrySetResult(ChoiceOption.Second);
        }
    }
}
