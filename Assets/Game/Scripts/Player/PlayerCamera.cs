using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Player
{
    // Временно уводит камеру от глаз мамы, например к разделочной доске, и возвращает обратно.
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField, Min(0.01f)] private float _moveDuration = 0.9f;

        private Vector3 _eyesPosition;
        private Quaternion _eyesRotation;

        public Camera Camera => _camera;

        /// <summary>Попадает ли точка в кадр. Препятствия не учитываются.</summary>
        public bool IsInFrame(Vector3 point)
        {
            Vector3 viewportPoint = _camera.WorldToViewportPoint(point);

            return viewportPoint.z > 0f
                && viewportPoint.x is > 0f and < 1f
                && viewportPoint.y is > 0f and < 1f;
        }

        public UniTask MoveToAsync(Transform view, CancellationToken cancellationToken)
        {
            Transform cameraTransform = _camera.transform;
            Vector3 startPosition = cameraTransform.position;
            Quaternion startRotation = cameraTransform.rotation;

            _eyesPosition = cameraTransform.localPosition;
            _eyesRotation = cameraTransform.localRotation;

            return SmoothTransition.RunAsync(_moveDuration, progress =>
            {
                cameraTransform.SetPositionAndRotation(
                    Vector3.Lerp(startPosition, view.position, progress),
                    Quaternion.Slerp(startRotation, view.rotation, progress));
            }, cancellationToken);
        }

        public UniTask ReturnAsync(CancellationToken cancellationToken)
        {
            Transform cameraTransform = _camera.transform;
            Vector3 startPosition = cameraTransform.localPosition;
            Quaternion startRotation = cameraTransform.localRotation;

            return SmoothTransition.RunAsync(_moveDuration, progress =>
            {
                cameraTransform.SetLocalPositionAndRotation(
                    Vector3.Lerp(startPosition, _eyesPosition, progress),
                    Quaternion.Slerp(startRotation, _eyesRotation, progress));
            }, cancellationToken);
        }
    }
}
