using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenCaption : MonoBehaviour, IScreenCaption
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0f), Tooltip("Время появления и такое же время исчезновения, секунды.")] private float _fadeDuration = 0.5f;

        public async UniTask PlayAsync(string text, float duration, CancellationToken cancellationToken)
        {
            float fadeDuration = Mathf.Min(_fadeDuration, duration * 0.5f);

            _text.text = text;

            try
            {
                await SmoothTransition.RunAsync(fadeDuration, SetAlpha, cancellationToken);
                await UniTask.Delay(TimeSpan.FromSeconds(duration - fadeDuration * 2f), cancellationToken: cancellationToken);
                await SmoothTransition.RunAsync(fadeDuration, progress => SetAlpha(1f - progress), cancellationToken);
            }
            finally
            {
                SetAlpha(0f);
            }
        }

        private void SetAlpha(float alpha)
        {
            if (_group != null)
            {
                _group.alpha = alpha;
            }
        }
    }
}
