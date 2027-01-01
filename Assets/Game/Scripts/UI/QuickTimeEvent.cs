using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using VContainer;

namespace Game.Scripts.UI
{
    public class QuickTimeEvent : MonoBehaviour, IQuickTimeEvent
    {
        [SerializeField] private InputActionReference _pressAction;
        [SerializeField] private GameObject _panel;
        [SerializeField] private Image _ring;

        [Header("Размер кольца относительно кнопки")]
        [SerializeField, Min(1f), Tooltip("В начале.")] private float _startScale = 2.5f;
        [SerializeField, Min(0f), Tooltip("С этого размера можно нажимать.")] private float _pressScale = 1f;
        [SerializeField, Min(0f), Tooltip("Меньше этого размера нажимать уже поздно.")] private float _lateScale = 0.6f;

        [Header("Цвет кольца")]
        [SerializeField] private Color _pressColor = Color.green;
        [SerializeField, Tooltip("Рано или поздно.")] private Color _missColor = Color.red;

        private IGamePause _pause;

        private bool CanPress => _ring.transform.localScale.x <= _pressScale && _ring.transform.localScale.x >= _lateScale;

        [Inject]
        public void Construct(IGamePause pause)
        {
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
        }

        public async UniTask PlayAsync(float duration, CancellationToken cancellationToken)
        {
            float elapsed = 0f;

            _pressAction.action.Enable();
            ShowRing(0f);
            SetPanelVisible(true);

            try
            {
                while (true)
                {
                    await UniTask.NextFrame(cancellationToken);

                    if (_pause.IsPaused)
                    {
                        continue;
                    }

                    bool isPressed = _pressAction.action.WasPressedThisFrame();

                    // Нажатие оценивается по кольцу, которое игрок видел на экране.
                    if (isPressed && CanPress)
                    {
                        return;
                    }

                    elapsed += Time.unscaledDeltaTime;

                    if (isPressed || elapsed >= duration)
                    {
                        elapsed = 0f;
                    }

                    ShowRing(elapsed / duration);
                }
            }
            finally
            {
                _pressAction.action.Disable();
                SetPanelVisible(false);
            }
        }

        public async UniTask<bool> WaitForPressAsync(float duration, CancellationToken cancellationToken)
        {
            float elapsed = 0f;

            _pressAction.action.Enable();

            try
            {
                while (elapsed < duration)
                {
                    await UniTask.NextFrame(cancellationToken);

                    if (_pause.IsPaused)
                    {
                        continue;
                    }

                    if (_pressAction.action.WasPressedThisFrame())
                    {
                        return true;
                    }

                    elapsed += Time.unscaledDeltaTime;
                }

                return false;
            }
            finally
            {
                _pressAction.action.Disable();
            }
        }

        private void ShowRing(float progress)
        {
            _ring.transform.localScale = Vector3.one * Mathf.Lerp(_startScale, 0f, progress);
            _ring.color = CanPress ? _pressColor : _missColor;
        }

        private void SetPanelVisible(bool isVisible)
        {
            // При выходе из игры интерфейс может быть уничтожен раньше, чем остановится сценарий.
            if (_panel != null)
            {
                _panel.SetActive(isVisible);
            }
        }
    }
}
