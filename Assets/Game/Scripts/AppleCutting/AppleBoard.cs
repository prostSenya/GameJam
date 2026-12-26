using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.AppleCutting
{
    /// <summary>
    /// Разделочная доска. В её локальных координатах X направлен вправо от мамы, Z — от мамы, линии разрезов идут вдоль Z.
    /// </summary>
    public class AppleBoard : MonoBehaviour
    {
        private const float RayDistance = 5f;

        [SerializeField] private InputActionReference _pointAction;
        [SerializeField] private InputActionReference _cutAction;
        [SerializeField, Tooltip("Отсюда камера смотрит на доску.")] private Transform _view;

        [Header("Яблоко")]
        [SerializeField] private Transform _apple;
        [SerializeField, Tooltip("Слева направо.")] private Transform[] _slices = new Transform[0];
        [SerializeField, Tooltip("Слева направо, на одну меньше, чем долек.")] private GameObject[] _cutLines = new GameObject[0];
        [SerializeField, Min(0f)] private float _sliceGap = 0.02f;
        [SerializeField, Min(0.01f)] private float _separationDuration = 0.2f;

        [Header("Нож")]
        [SerializeField] private Transform _knife;
        [SerializeField, Min(0f)] private float _knifeRaisedHeight = 0.05f;
        [SerializeField, Min(0f), Tooltip("Высота, на которой мышь ведёт нож по яблоку.")] private float _pointerHeight = 0.09f;

        [Header("Разрез")]
        [SerializeField, Min(0f)] private float _lineHalfLength = 0.08f;
        [SerializeField, Min(0f)] private float _startZone = 0.04f;
        [SerializeField, Min(0f)] private float _tolerance = 0.025f;

        [Header("Миска")]
        [SerializeField] private Transform _bowl;
        [SerializeField, Tooltip("Места долек в миске.")] private Transform[] _bowlSlots = new Transform[0];
        [SerializeField, Min(0.01f)] private float _flightDuration = 0.6f;
        [SerializeField, Min(0f)] private float _flightHeight = 0.15f;

        public Transform View => _view;
        public Transform Apple => _apple;
        public Transform Bowl => _bowl;

        private void Awake()
        {
            _knife.gameObject.SetActive(false);
            _apple.gameObject.SetActive(false);

            foreach (GameObject line in _cutLines)
            {
                line.SetActive(false);
            }
        }

        private void OnEnable()
        {
            _pointAction.action.Enable();
            _cutAction.action.Enable();
        }

        private void OnDisable()
        {
            _pointAction.action.Disable();
            _cutAction.action.Disable();
        }

        /// <summary>Перекладывает яблоко из рук дочки на доску.</summary>
        public UniTask TakeAppleAsync(CancellationToken cancellationToken)
        {
            _apple.SetParent(transform, true);

            return FlyAsync(_apple, Vector3.zero, Quaternion.identity, cancellationToken);
        }

        public async UniTask CutAsync(Camera view, CancellationToken cancellationToken)
        {
            _knife.gameObject.SetActive(true);

            for (int i = 0; i < _cutLines.Length; i++)
            {
                _cutLines[i].SetActive(true);
                await WaitForCutAsync(view, _cutLines[i].transform.localPosition.x, cancellationToken);
                _cutLines[i].SetActive(false);
                await SeparateAsync(i, cancellationToken);
            }

            _knife.gameObject.SetActive(false);
        }

        public async UniTask FillBowlAsync(Camera view, CancellationToken cancellationToken)
        {
            await WaitForSliceClickAsync(view, cancellationToken);

            var flights = new UniTask[_slices.Length];

            for (int i = 0; i < _slices.Length; i++)
            {
                _slices[i].SetParent(_bowlSlots[i], true);
                flights[i] = FlyAsync(_slices[i], Vector3.zero, Quaternion.identity, cancellationToken);
            }

            await UniTask.WhenAll(flights);
        }

        private async UniTask WaitForCutAsync(Camera view, float lineX, CancellationToken cancellationToken)
        {
            var stroke = new CutStroke(_lineHalfLength, _startZone, _tolerance);
            bool isCut = false;

            while (!isCut)
            {
                await UniTask.NextFrame(cancellationToken);

                Vector3 pointer = GetPointer(view);
                bool isPressed = _cutAction.action.IsPressed();

                _knife.localPosition = new Vector3(pointer.x, isPressed ? 0f : _knifeRaisedHeight, pointer.z);

                if (isPressed)
                {
                    isCut = stroke.Move(new Vector2(pointer.x - lineX, pointer.z));
                }
                else
                {
                    stroke.Cancel();
                }
            }
        }

        // Всё, что слева от разреза, отодвигается влево, поэтому следующие линии остаются на месте.
        private UniTask SeparateAsync(int cutIndex, CancellationToken cancellationToken)
        {
            float applied = 0f;

            return SmoothTransition.RunAsync(_separationDuration, progress =>
            {
                float step = (progress - applied) * _sliceGap;
                applied = progress;

                for (int i = 0; i <= cutIndex; i++)
                {
                    _slices[i].localPosition += Vector3.left * step;
                }
            }, cancellationToken);
        }

        private async UniTask WaitForSliceClickAsync(Camera view, CancellationToken cancellationToken)
        {
            bool isClicked = false;

            while (!isClicked)
            {
                await UniTask.NextFrame(cancellationToken);

                isClicked = _cutAction.action.WasPressedThisFrame()
                            && Physics.Raycast(GetPointerRay(view), out RaycastHit hit, RayDistance,
                                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)
                            && hit.transform.IsChildOf(_apple);
            }
        }

        private UniTask FlyAsync(Transform item, Vector3 localPosition, Quaternion localRotation,
            CancellationToken cancellationToken)
        {
            Vector3 startPosition = item.localPosition;
            Quaternion startRotation = item.localRotation;

            return SmoothTransition.RunAsync(_flightDuration, progress =>
            {
                float height = Mathf.Sin(progress * Mathf.PI) * _flightHeight;

                item.SetLocalPositionAndRotation(
                    Vector3.Lerp(startPosition, localPosition, progress) + Vector3.up * height,
                    Quaternion.Slerp(startRotation, localRotation, progress));
            }, cancellationToken);
        }

        private Vector3 GetPointer(Camera view)
        {
            Ray ray = GetPointerRay(view);
            var plane = new Plane(transform.up, transform.TransformPoint(Vector3.up * _pointerHeight));

            return plane.Raycast(ray, out float distance)
                ? transform.InverseTransformPoint(ray.GetPoint(distance))
                : _knife.localPosition;
        }

        private Ray GetPointerRay(Camera view)
        {
            return view.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());
        }
    }
}
