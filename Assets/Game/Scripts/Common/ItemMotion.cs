using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.Common
{
    // Перемещение предметов, которые мама берёт и кладёт без рук в кадре.
    public static class ItemMotion
    {
        /// <summary>Сразу кладёт предмет в точку parent и привязывает к ней.</summary>
        public static void PutInto(Transform item, Transform parent)
        {
            item.SetParent(parent, false);
            item.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public static UniTask MoveAsync(Transform item, Transform target, float duration,
            CancellationToken cancellationToken, float height = 0f)
        {
            return MoveAsync(item, new Pose(target.position, target.rotation), duration, cancellationToken, height);
        }

        /// <param name="height">Высота дуги в её середине. Ноль — по прямой.</param>
        public static UniTask MoveAsync(Transform item, Pose target, float duration,
            CancellationToken cancellationToken, float height = 0f)
        {
            Vector3 startPosition = item.position;
            Quaternion startRotation = item.rotation;

            return SmoothTransition.RunAsync(duration, progress =>
            {
                float rise = Mathf.Sin(progress * Mathf.PI) * height;

                item.SetPositionAndRotation(
                    Vector3.Lerp(startPosition, target.position, progress) + Vector3.up * rise,
                    Quaternion.Slerp(startRotation, target.rotation, progress));
            }, cancellationToken);
        }
    }
}
