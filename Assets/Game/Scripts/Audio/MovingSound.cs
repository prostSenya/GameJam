using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Audio
{
    // Источник звука, который проходит от одной точки до другой за время записи. Например, шаги за дверью.
    public class MovingSound : MonoBehaviour
    {
        [SerializeField] private Transform _from;
        [SerializeField] private Transform _to;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния звука не слышно, метры.")] private float _maxDistance = 12f;

        /// <summary>Если запись не указана, завершается сразу.</summary>
        public UniTask PlayAsync(IAudioService audioService, AudioAsset asset, CancellationToken cancellationToken)
        {
            if (audioService == null)
            {
                throw new ArgumentNullException(nameof(audioService));
            }

            if (asset == null)
            {
                return UniTask.CompletedTask;
            }

            transform.position = _from.position;
            audioService.PlayOneShotOn(asset, transform, _maxDistance);

            return SmoothTransition.RunAsync(asset.MaxDuration,
                progress => transform.position = Vector3.Lerp(_from.position, _to.position, progress), cancellationToken);
        }
    }
}
