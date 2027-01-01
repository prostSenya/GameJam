using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ExplanationOverlay : MonoBehaviour, IExplanationOverlay
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _dim;
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0f), Tooltip("Время появления и исчезновения, секунды.")] private float _fadeDuration = 0.3f;

        [Header("Сильное затемнение, текст в центре")]
        [SerializeField, Range(0f, 1f)] private float _darkAlpha = 0.86f;
        [SerializeField, Tooltip("Высота нижнего края текста относительно центра экрана.")] private float _darkTextOffset = 50f;

        [Header("Слабое затемнение, текст внизу, предмет в центре виден")]
        [SerializeField, Range(0f, 1f)] private float _lightAlpha = 0.6f;
        [SerializeField, Tooltip("Высота нижнего края текста относительно центра экрана.")] private float _lightTextOffset = -400f;

        public UniTask ShowAsync(string text, ExplanationStyle style, CancellationToken cancellationToken)
        {
            bool isLight = style == ExplanationStyle.Light;
            Color dim = _dim.color;

            dim.a = isLight ? _lightAlpha : _darkAlpha;
            _dim.color = dim;
            _text.rectTransform.anchoredPosition = new Vector2(0f, isLight ? _lightTextOffset : _darkTextOffset);
            _text.text = text;

            return SmoothTransition.RunAsync(_fadeDuration, SetAlpha, cancellationToken, isUnscaled: true);
        }

        public UniTask HideAsync(CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(_fadeDuration, progress => SetAlpha(1f - progress), cancellationToken, isUnscaled: true);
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
