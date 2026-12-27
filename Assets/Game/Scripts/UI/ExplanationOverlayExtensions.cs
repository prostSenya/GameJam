using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    public static class ExplanationOverlayExtensions
    {
        /// <summary>
        /// Действие доступно сразу. Пояснение уходит, как только игрок сделал то, о чём в нём сказано, и больше не появляется.
        /// </summary>
        public static async UniTask ShowUntilAsync(this IExplanationOverlay explanation, string text, Func<bool> isDone,
            CancellationToken cancellationToken)
        {
            if (isDone())
            {
                return;
            }

            await explanation.ShowAsync(text, ExplanationStyle.Light, cancellationToken);
            await UniTask.WaitUntil(isDone, cancellationToken: cancellationToken);
            await explanation.HideAsync(cancellationToken);
        }
    }
}
