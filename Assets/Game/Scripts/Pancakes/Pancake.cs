using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    /// <summary>
    /// Блин на сковороде. Начало координат — середина его толщины. Материалы меша: нижняя сторона, верхняя сторона, край.
    /// </summary>
    public class Pancake : MonoBehaviour
    {
        private const int EdgeMaterial = 2;
        private const int CrumpleShape = 0;
        private const float FullShapeWeight = 100f;
        private const float HalfTurn = 180f;

        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

        [SerializeField] private SkinnedMeshRenderer _renderer;
        [SerializeField, Tooltip("Наклоняется, когда мама приподнимает край.")] private Transform _tilt;
        [SerializeField, Min(0f)] private float _radius = 0.09f;
        [SerializeField, Tooltip("Цвет стороны: слева сырое тесто, справа подгоревший блин.")] private Gradient _crust = new();

        [Header("Пузырьки")]
        [SerializeField] private Transform[] _bubbles = new Transform[0];
        [SerializeField, Min(0.01f)] private float _bubbleGrowDuration = 0.8f;

        [Header("Приподнятый край")]
        [SerializeField, Range(0f, 90f)] private float _liftAngle = 28f;
        [SerializeField, Min(0.01f)] private float _liftDuration = 0.5f;

        private MaterialPropertyBlock _properties;
        private Vector3[] _bubbleScales;
        private float _bubbleSize;
        private int _cookingSide;

        public bool IsLifted { get; private set; }

        private bool IsFlipped => _cookingSide != 0;

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _bubbleScales = Array.ConvertAll(_bubbles, bubble => bubble.localScale);
            SetBubbleSize(0f);

            for (int i = 0; i <= EdgeMaterial; i++)
            {
                SetColor(i, 0f);
            }
        }

        /// <param name="heat">Прожарка нижней стороны: 0 — сырая, 1 — подгорела.</param>
        /// <param name="isReady">Сторона уже поджарилась. На сыром тесте сверху появляются пузырьки.</param>
        public void SetHeat(float heat, bool isReady)
        {
            SetColor(_cookingSide, heat);
            SetColor(EdgeMaterial, heat);

            if (isReady && !IsFlipped && _bubbleSize < 1f)
            {
                SetBubbleSize(Mathf.MoveTowards(_bubbleSize, 1f, Time.deltaTime / _bubbleGrowDuration));
            }
        }

        /// <summary>Тесто растекается по сковороде.</summary>
        public UniTask SpreadAsync(float duration, CancellationToken cancellationToken)
        {
            transform.localScale = Vector3.zero;

            return SmoothTransition.RunAsync(duration,
                progress => transform.localScale = new Vector3(progress, 1f, progress), cancellationToken);
        }

        /// <summary>Правый край поднимается и опускается обратно.</summary>
        public async UniTask LiftEdgeAsync(CancellationToken cancellationToken)
        {
            // Блин переворачивается через левый край, поэтому после переворота слева оказывается другая его сторона.
            Vector3 pivot = Vector3.left * (IsFlipped ? -_radius : _radius);

            IsLifted = true;

            await SmoothTransition.RunAsync(_liftDuration, progress =>
            {
                Quaternion rotation = Quaternion.AngleAxis(Mathf.Sin(progress * Mathf.PI) * _liftAngle, Vector3.forward);

                _tilt.SetLocalPositionAndRotation(pivot - rotation * pivot, rotation);
            }, cancellationToken);

            IsLifted = false;
        }

        /// <param name="isCrumpled">Блин складывается комом.</param>
        public async UniTask FlipAsync(float duration, float height, bool isCrumpled, CancellationToken cancellationToken)
        {
            Vector3 startPosition = transform.localPosition;
            Quaternion startRotation = transform.localRotation;

            await SmoothTransition.RunAsync(duration, progress =>
            {
                transform.SetLocalPositionAndRotation(
                    startPosition + Vector3.up * (Mathf.Sin(progress * Mathf.PI) * height),
                    Quaternion.AngleAxis(HalfTurn * progress, Vector3.forward) * startRotation);
                SetBubbleSize(Mathf.Min(_bubbleSize, Mathf.Clamp01(1f - progress * 2f)));

                if (isCrumpled)
                {
                    _renderer.SetBlendShapeWeight(CrumpleShape, progress * FullShapeWeight);
                }
            }, cancellationToken);

            _cookingSide = 1 - _cookingSide;
        }

        private void SetColor(int materialIndex, float heat)
        {
            _properties.SetColor(BaseColorProperty, _crust.Evaluate(heat));
            _renderer.SetPropertyBlock(_properties, materialIndex);
        }

        private void SetBubbleSize(float size)
        {
            _bubbleSize = size;

            for (int i = 0; i < _bubbles.Length; i++)
            {
                _bubbles[i].localScale = _bubbleScales[i] * size;
            }
        }
    }
}
