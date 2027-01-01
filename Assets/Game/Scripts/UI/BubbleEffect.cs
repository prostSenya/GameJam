using UnityEngine;

namespace Game.Scripts.UI
{
    // Элемент «надувается» чуть больше своего размера и возвращается к нему. Масштаб идёт от точки опоры элемента.
    public class BubbleEffect : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _duration = 0.6f;
        [SerializeField, Tooltip("Масштаб за время эффекта. Последнее значение должно быть 1.")]
        private AnimationCurve _scale = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        private float _elapsed;

        private void Update()
        {
            _elapsed += Time.deltaTime;
            ApplyScale();

            if (_elapsed >= _duration)
            {
                enabled = false;
            }
        }

        private void OnDisable()
        {
            transform.localScale = Vector3.one;
        }

        public void Play()
        {
            _elapsed = 0f;
            enabled = true;
            ApplyScale();
        }

        private void ApplyScale()
        {
            transform.localScale = Vector3.one * _scale.Evaluate(_elapsed / _duration);
        }
    }
}
