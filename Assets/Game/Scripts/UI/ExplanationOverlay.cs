using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ExplanationOverlay : MonoBehaviour, IExplanationOverlay
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0f), Tooltip("Время появления и исчезновения, секунды.")] private float _fadeDuration = 0.3f;

        public UniTask ShowAsync(string text, CancellationToken cancellationToken)
        {
            _text.text = text;

            return SmoothTransition.RunAsync(_fadeDuration, SetAlpha, cancellationToken);
        }

        public UniTask HideAsync(CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(_fadeDuration, progress => SetAlpha(1f - progress), cancellationToken);
        }

        private void SetAlpha(float alpha)
        {
            // При выходе из игры интерфейс может быть уничтожен раньше, чем остановится сценарий.
            if (_group != null)
            {
                _group.alpha = alpha;
            }
        }
    }
}
