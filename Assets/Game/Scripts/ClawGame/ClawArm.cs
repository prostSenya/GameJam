using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.ClawGame
{
    // Клешня автомата: рельса ездит вдоль автомата, каретка — поперёк, поршень опускает захват.
    // Положение считается в локальных координатах этого объекта.
    public class ClawArm : MonoBehaviour
    {
        [SerializeField, Tooltip("Ездит по Z.")] private Transform _rail;
        [SerializeField, Tooltip("Ездит по X вместе с рельсой.")] private Transform _carriage;
        [SerializeField, Tooltip("Опускается по Y.")] private Transform _piston;
        [SerializeField, Tooltip("Вытягивается, пока поршень опускается.")] private Transform _rod;
        [SerializeField, Tooltip("Середина захвата. К ней прикрепляется игрушка.")] private Transform _grip;
        [SerializeField] private Transform[] _fingers = new Transform[0];

        [Header("Движение")]
        [SerializeField, Tooltip("Наименьшие X и Z.")] private Vector2 _minPosition = new(-0.3f, -0.24f);
        [SerializeField, Tooltip("Наибольшие X и Z.")] private Vector2 _maxPosition = new(0.3f, 0.226f);
        [SerializeField, Min(0.01f)] private float _speed = 0.4f;
        [SerializeField, Min(0.01f)] private float _verticalSpeed = 0.45f;
        [SerializeField, Min(0.01f), Tooltip("Длина штока в поднятом положении.")] private float _rodLength = 0.1174f;

        [Header("Пальцы, градусы")]
        [SerializeField] private float _openAngle = -43f;
        [SerializeField] private float _closedAngle = 8f;
        [SerializeField, Min(0.01f), Tooltip("Секунды.")] private float _gripDuration = 0.5f;

        [Header("Звук")]
        [SerializeField, Tooltip("Гул мотора. Включён, пока клешня движется.")] private GameObject _motor;

        private Quaternion[] _fingerRests;
        private Vector3 _pistonRest;
        private Vector3 _rodRest;
        private float _depth;
        private float _angle;

        public Transform Grip => _grip;

        private Vector2 Position
        {
            get
            {
                Vector3 position = transform.InverseTransformPoint(_grip.position);

                return new Vector2(position.x, position.z);
            }
        }

        private void Awake()
        {
            _pistonRest = _piston.localPosition;
            _rodRest = _rod.localScale;
            _fingerRests = new Quaternion[_fingers.Length];

            for (int i = 0; i < _fingers.Length; i++)
            {
                _fingerRests[i] = _fingers[i].localRotation;
            }

            SetAngle(_openAngle);
            _motor.SetActive(false);
        }

        /// <summary>Сдвигает клешню за один кадр. Ноль останавливает мотор.</summary>
        /// <param name="direction">Направление в мировых координатах, высота не учитывается.</param>
        public void Steer(Vector3 direction)
        {
            Vector3 local = transform.InverseTransformDirection(direction);
            var step = new Vector2(local.x, local.z);
            Vector2 start = Position;

            MoveTo(start + step * (_speed * Time.deltaTime));
            _motor.SetActive((Position - start).sqrMagnitude > Mathf.Epsilon);
        }

        public async UniTask MoveOverAsync(Vector3 point, CancellationToken cancellationToken)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            var target = new Vector2(local.x, local.z);
            Vector2 start = Position;

            _motor.SetActive(true);
            await SmoothTransition.RunAsync(Vector2.Distance(start, target) / _speed,
                progress => MoveTo(Vector2.Lerp(start, target, progress)), cancellationToken);
            _motor.SetActive(false);
        }

        /// <summary>Опускает захват до высоты point.</summary>
        public UniTask LowerToAsync(Vector3 point, CancellationToken cancellationToken)
        {
            float distance = transform.InverseTransformPoint(_grip.position).y - transform.InverseTransformPoint(point).y;

            return MoveVerticallyAsync(_depth + distance, cancellationToken);
        }

        public UniTask RaiseAsync(CancellationToken cancellationToken)
        {
            return MoveVerticallyAsync(0f, cancellationToken);
        }

        public UniTask CloseAsync(CancellationToken cancellationToken)
        {
            return TurnFingersAsync(_closedAngle, cancellationToken);
        }

        public UniTask OpenAsync(CancellationToken cancellationToken)
        {
            return TurnFingersAsync(_openAngle, cancellationToken);
        }

        private async UniTask MoveVerticallyAsync(float depth, CancellationToken cancellationToken)
        {
            float start = _depth;

            _motor.SetActive(true);
            await SmoothTransition.RunAsync(Mathf.Abs(depth - start) / _verticalSpeed,
                progress => SetDepth(Mathf.Lerp(start, depth, progress)), cancellationToken);
            _motor.SetActive(false);
        }

        private UniTask TurnFingersAsync(float angle, CancellationToken cancellationToken)
        {
            float start = _angle;

            return SmoothTransition.RunAsync(_gripDuration,
                progress => SetAngle(Mathf.Lerp(start, angle, progress)), cancellationToken);
        }

        private void MoveTo(Vector2 target)
        {
            Vector2 offset = Vector2.Max(_minPosition, Vector2.Min(_maxPosition, target)) - Position;

            _rail.localPosition += Vector3.forward * offset.y;
            _carriage.localPosition += Vector3.right * offset.x;
        }

        private void SetDepth(float depth)
        {
            _depth = depth;
            _piston.localPosition = _pistonRest + Vector3.down * depth;
            _rod.localScale = Vector3.Scale(_rodRest, new Vector3(1f, 1f + depth / _rodLength, 1f));
        }

        private void SetAngle(float angle)
        {
            _angle = angle;

            for (int i = 0; i < _fingers.Length; i++)
            {
                _fingers[i].localRotation = _fingerRests[i] * Quaternion.AngleAxis(angle, Vector3.right);
            }
        }
    }
}
