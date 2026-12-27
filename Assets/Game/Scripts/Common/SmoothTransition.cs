using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.Common
{
    public static class SmoothTransition
    {
        /// <summary>
        /// Каждый кадр передаёт в <paramref name="apply"/> сглаженное значение от 0 до 1. Последнее значение всегда 1.
        /// </summary>
        /// <param name="isUnscaled">Идёт и при остановленном времени.</param>
        public static async UniTask RunAsync(float duration, Action<float> apply, CancellationToken cancellationToken,
            bool isUnscaled = false)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                await UniTask.NextFrame(cancellationToken);

                elapsed += isUnscaled ? Time.unscaledDeltaTime : Time.deltaTime;
                apply(Mathf.SmoothStep(0f, 1f, elapsed / duration));
            }

            apply(1f);
        }
    }
}
