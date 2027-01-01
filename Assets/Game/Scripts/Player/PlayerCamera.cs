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
        private bool _isAway;
        private float _roll;
        private float _drop;

        public Camera Camera => _camera;

        /// <summary>Попадает ли точка в кадр. Препятствия не учитываются.</summary>
        public bool IsInFrame(Vector3 point)
        {
            Vector3 viewportPoint = _camera.WorldToViewportPoint(point);

            return viewportPoint.z > 0f
                && viewportPoint.x is > 0f and < 1f
                && viewportPoint.y is > 0f and < 1f;
        }

        /// <summary>Можно вызывать несколько раз подряд: вернётся камера всё равно к глазам.</summary>
        public UniTask MoveToAsync(Transform view, CancellationToken cancellationToken)
        {
            Transform cameraTransform = _camera.transform;
            Vector3 startPosition = cameraTransform.position;
            Quaternion startRotation = cameraTransform.rotation;

            if (!_isAway)
            {
                _eyesPosition = cameraTransform.localPosition;
                _eyesRotation = cameraTransform.localRotation;
                _isAway = true;
            }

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

            _isAway = false;

            return SmoothTransition.RunAsync(_moveDuration, progress =>
            {
                cameraTransform.SetLocalPositionAndRotation(
                    Vector3.Lerp(startPosition, _eyesPosition, progress),
                    Quaternion.Slerp(startRotation, _eyesRotation, progress));
            }, cancellationToken);
        }

        /// <summary>Наклоняет голову вбок и опускает её. Нули возвращают камеру в обычное положение.</summary>
        public UniTask TiltAsync(float roll, float drop, float duration, CancellationToken cancellationToken)
        {
            float startRoll = _roll;
            float startDrop = _drop;

            return SmoothTransition.RunAsync(duration, progress => SetTilt(
                Mathf.Lerp(startRoll, roll, progress),
                Mathf.Lerp(startDrop, drop, progress)), cancellationToken);
        }

        // Наклон добавляется к текущему взгляду, поэтому камера возвращается точно туда, где была.
        private void SetTilt(float roll, float drop)
        {
            Transform cameraTransform = _camera.transform;

            cameraTransform.localPosition += Vector3.up * (_drop - drop);
            cameraTransform.localRotation *= Quaternion.Euler(0f, 0f, roll - _roll);
            _roll = roll;
            _drop = drop;
        }
    }
}
