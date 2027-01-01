using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Common;
using Game.Scripts.Highlighting;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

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

        [Header("Яблоки")]
        [SerializeField, Tooltip("В том порядке, в котором мама их режет. Первое уже лежит на доске.")] private Apple[] _apples = new Apple[0];
        [SerializeField, Tooltip("Слева направо, на одну меньше, чем долек.")] private CutLine[] _cutLines = new CutLine[0];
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
        [SerializeField, Tooltip("Места долек в миске, по одному на каждую дольку всех яблок. Снизу вверх.")] private Transform[] _bowlSlots = new Transform[0];
        [SerializeField, Min(0.01f)] private float _flightDuration = 0.6f;
        [SerializeField, Min(0f)] private float _flightHeight = 0.15f;

        [Header("Звук")]
        [SerializeField, Tooltip("Нож дошёл до конца линии. Пока не указан, разрез беззвучный.")] private AudioAsset _cutSound;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния звука не слышно, метры.")] private float _soundDistance = 6f;

        private IAudioService _audioService;
        private int _filledSlots;

        public IReadOnlyList<Apple> Apples => _apples;

        /// <summary>Игрок уже хоть раз правильно начал разрез.</summary>
        public bool HasStartedCutting { get; private set; }

        /// <summary>Игрок уже хоть раз кликнул по долькам.</summary>
        public bool HasClickedSlices { get; private set; }

        public Transform View => _view;
        public Transform Bowl => _bowl;

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

        private void Awake()
        {
            _knife.gameObject.SetActive(false);

            foreach (CutLine line in _cutLines)
            {
                line.gameObject.SetActive(false);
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

        /// <summary>Перекладывает яблоко на доску. То, что уже на ней, остаётся на месте.</summary>
        public UniTask PlaceAsync(Apple apple, CancellationToken cancellationToken)
        {
            return apple.transform.localPosition == Vector3.zero
                ? UniTask.CompletedTask
                : FlyAsync(apple.transform, Vector3.zero, Quaternion.identity, cancellationToken);
        }

        public async UniTask CutAsync(Apple apple, Camera view, CancellationToken cancellationToken)
        {
            _knife.gameObject.SetActive(true);

            for (int i = 0; i < _cutLines.Length; i++)
            {
                _cutLines[i].gameObject.SetActive(true);
                await WaitForCutAsync(view, _cutLines[i], cancellationToken);
                PlayCutSound();
                await SeparateAsync(apple, i, cancellationToken);
                _cutLines[i].gameObject.SetActive(false);
            }

            _knife.gameObject.SetActive(false);
        }

        public async UniTask FillBowlAsync(Apple apple, Camera view, CancellationToken cancellationToken)
        {
            apple.Highlight.SetState(HighlightState.Aimed);
            await WaitForSliceClickAsync(apple, view, cancellationToken);
            HasClickedSlices = true;
            apple.Highlight.SetState(HighlightState.None);

            var flights = new UniTask[apple.Slices.Count];

            for (int i = 0; i < flights.Length; i++)
            {
                Transform slice = apple.Slices[i];

                slice.SetParent(_bowlSlots[_filledSlots], true);
                flights[i] = FlyAsync(slice, Vector3.zero, Quaternion.identity, cancellationToken);
                _filledSlots++;
            }

            await UniTask.WhenAll(flights);
        }

        private async UniTask WaitForCutAsync(Camera view, CutLine line, CancellationToken cancellationToken)
        {
            var stroke = new CutStroke(_lineHalfLength, _startZone, _tolerance);
            float lineX = line.transform.localPosition.x;

            line.Show(stroke);

            while (stroke.State != CutStrokeState.Completed)
            {
                await UniTask.NextFrame(cancellationToken);

                Vector3 pointer = GetPointer(view);
                bool isPressed = _cutAction.action.IsPressed();

                _knife.localPosition = new Vector3(pointer.x, isPressed ? 0f : _knifeRaisedHeight, pointer.z);

                if (isPressed)
                {
                    stroke.Move(new Vector2(pointer.x - lineX, pointer.z));
                    HasStartedCutting |= stroke.State is CutStrokeState.Cutting or CutStrokeState.Completed;
                }
                else
                {
                    stroke.Release();
                }

                line.Show(stroke);
            }
        }

        private void PlayCutSound()
        {
            if (_cutSound != null)
            {
                _audioService.PlayOneShotAt(_cutSound, transform.position, _soundDistance);
            }
        }

        // Всё, что слева от разреза, отодвигается влево, поэтому следующие линии остаются на месте.
        private UniTask SeparateAsync(Apple apple, int cutIndex, CancellationToken cancellationToken)
        {
            float applied = 0f;

            return SmoothTransition.RunAsync(_separationDuration, progress =>
            {
                float step = (progress - applied) * _sliceGap;
                applied = progress;

                for (int i = 0; i <= cutIndex; i++)
                {
                    apple.Slices[i].localPosition += Vector3.left * step;
                }
            }, cancellationToken);
        }

        private async UniTask WaitForSliceClickAsync(Apple apple, Camera view, CancellationToken cancellationToken)
        {
            bool isClicked = false;

            while (!isClicked)
            {
                await UniTask.NextFrame(cancellationToken);

                isClicked = _cutAction.action.WasPressedThisFrame()
                            && Physics.Raycast(GetPointerRay(view), out RaycastHit hit, RayDistance,
                                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide)
                            && hit.transform.IsChildOf(apple.transform);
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
