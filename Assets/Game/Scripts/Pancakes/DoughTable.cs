using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    /// <summary>
    /// Место, где мама замешивает тесто. Середина миски — начало локальных координат, Y направлен вверх.
    /// </summary>
    public class DoughTable : MonoBehaviour
    {
        private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

        [SerializeField] private ScenePointer _pointer;
        [SerializeField, Tooltip("Отсюда камера смотрит на миску.")] private Transform _view;
        [SerializeField, Tooltip("Ждёт в стороне и встаёт сюда, когда мама начинает готовить.")] private Transform _bowl;
        [SerializeField, Min(0.01f)] private float _bowlMoveDuration = 0.8f;
        [SerializeField, Min(0f)] private float _bowlMoveHeight = 0.2f;
        [SerializeField, Tooltip("В том порядке, в котором их нужно добавить.")] private Ingredient[] _ingredients = new Ingredient[0];

        [Header("Венчик")]
        [SerializeField] private Transform _whisk;
        [SerializeField, Tooltip("Наклон венчика в миске.")] private Vector3 _whiskAngles;
        [SerializeField, Min(0f), Tooltip("Высота, на которой мышь ведёт венчик.")] private float _whiskHeight = 0.03f;
        [SerializeField, Min(0f)] private float _whiskRaisedHeight = 0.05f;
        [SerializeField, Min(0f), Tooltip("Дальше от середины миски венчик не уходит.")] private float _whiskRadius = 0.07f;
        [SerializeField, Min(0f), Tooltip("Ближе к середине миски круги не считаются.")] private float _minStirRadius = 0.015f;

        [Header("Тесто")]
        [SerializeField, Tooltip("Молоко в миске. Постепенно становится тестом.")] private Renderer _dough;
        [SerializeField] private Color _doughColor = Color.white;
        [SerializeField, Tooltip("То, что растворяется при замесе: желтки и мука.")] private Transform[] _lumps = new Transform[0];

        private MaterialPropertyBlock _doughProperties;

        public Transform View => _view;
        public Transform Bowl => _bowl;

        /// <summary>Игрок уже добавил хотя бы один продукт.</summary>
        public bool HasAddedIngredient { get; private set; }

        /// <summary>Игрок уже начал водить венчиком.</summary>
        public bool HasStartedStirring { get; private set; }

        private void Awake()
        {
            _doughProperties = new MaterialPropertyBlock();
        }

        public UniTask PlaceBowlAsync(CancellationToken cancellationToken)
        {
            return ItemMotion.MoveAsync(_bowl, transform, _bowlMoveDuration, cancellationToken, _bowlMoveHeight);
        }

        public async UniTask AddIngredientsAsync(Camera view, CancellationToken cancellationToken)
        {
            foreach (Ingredient ingredient in _ingredients)
            {
                await ingredient.WaitForClickAsync(_pointer, view, cancellationToken);
                HasAddedIngredient = true;
                await ingredient.AddToBowlAsync(cancellationToken);
            }
        }

        public async UniTask StirAsync(int turns, Camera view, CancellationToken cancellationToken)
        {
            var stroke = new StirStroke(_minStirRadius);
            var whiskPlace = new Pose(_whisk.position, _whisk.rotation);
            Color milkColor = _dough.sharedMaterial.GetColor(BaseColorProperty);
            Vector3[] lumpScales = Array.ConvertAll(_lumps, lump => lump.localScale);

            while (stroke.Turns < turns)
            {
                await UniTask.NextFrame(cancellationToken);

                MoveWhisk(view, stroke);
                HasStartedStirring |= stroke.Turns > 0f;
                ShowMixing(Mathf.Clamp01(stroke.Turns / turns), milkColor, lumpScales);
            }

            await ItemMotion.MoveAsync(_whisk, whiskPlace, _bowlMoveDuration, cancellationToken, _bowlMoveHeight);
        }

        private void MoveWhisk(Camera view, StirStroke stroke)
        {
            var plane = new Plane(transform.up, transform.TransformPoint(Vector3.up * _whiskHeight));

            if (!_pointer.TryGetPoint(plane, view, out Vector3 worldPoint))
            {
                return;
            }

            Vector3 point = transform.InverseTransformPoint(worldPoint);
            var offset = new Vector2(point.x, point.z);

            if (_pointer.IsPressed)
            {
                stroke.Move(offset);
            }
            else
            {
                stroke.Release();
            }

            Vector2 position = Vector2.ClampMagnitude(offset, _whiskRadius);
            float height = _pointer.IsPressed ? _whiskHeight : _whiskHeight + _whiskRaisedHeight;

            _whisk.SetPositionAndRotation(transform.TransformPoint(new Vector3(position.x, height, position.y)),
                transform.rotation * Quaternion.Euler(_whiskAngles));
        }

        private void ShowMixing(float progress, Color milkColor, Vector3[] lumpScales)
        {
            _doughProperties.SetColor(BaseColorProperty, Color.Lerp(milkColor, _doughColor, progress));
            _dough.SetPropertyBlock(_doughProperties);

            for (int i = 0; i < _lumps.Length; i++)
            {
                _lumps[i].localScale = lumpScales[i] * (1f - progress);
            }
        }
    }
}
