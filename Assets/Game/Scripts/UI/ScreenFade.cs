using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFade : MonoBehaviour, IScreenFade
    {
        [SerializeField] private CanvasGroup _group;

        public void SetBlack(bool isBlack)
        {
            SetAlpha(isBlack ? 1f : 0f);
        }

        public UniTask FadeOutAsync(float duration, CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(duration, SetAlpha, cancellationToken);
        }

        public UniTask FadeInAsync(float duration, CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(duration, progress => SetAlpha(1f - progress), cancellationToken);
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
