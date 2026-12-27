using UnityEngine;

namespace Game.Scripts.UI
{
    // Звёздочка над целью задачи. Видна сквозь стены, а если цель вне кадра — прижимается к краю экрана с её стороны.
    public class TaskMarker : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Отступ от края экрана в долях его высоты.")] private float _edgeMargin = 0.09f;

        private Transform _target;
        private Camera _camera;

        private void LateUpdate()
        {
            // Цель может исчезнуть вместе со сценой раньше, чем закончится задача.
            if (_target == null || _camera == null)
            {
                Hide();
                return;
            }

            UpdatePosition();
        }

        public void Show(Transform target)
        {
            _target = target;
            _camera = Camera.main;
            gameObject.SetActive(true);

            if (_camera != null)
            {
                UpdatePosition();
            }
        }

        public void Hide()
        {
            _target = null;
            gameObject.SetActive(false);
        }

        private void UpdatePosition()
        {
            Vector3 screenPoint = _camera.WorldToScreenPoint(_target.position);
            var size = new Vector2(Screen.width, Screen.height);
            Vector2 center = size * 0.5f;
            Vector2 limit = center - Vector2.one * (_edgeMargin * size.y);
            Vector2 offset = (Vector2)screenPoint - center;
            bool isInFrame = screenPoint.z > 0f && Mathf.Abs(offset.x) <= limit.x && Mathf.Abs(offset.y) <= limit.y;

            transform.position = center + (isInFrame ? offset : GetEdgeOffset(limit));
        }

        // Для цели за спиной проекция на экран не подходит, поэтому направление берётся относительно камеры.
        private Vector2 GetEdgeOffset(Vector2 limit)
        {
            Vector2 direction = _camera.transform.InverseTransformPoint(_target.position);

            if (direction == Vector2.zero)
            {
                direction = Vector2.down;
            }

            float scale = Mathf.Min(limit.x / Mathf.Max(Mathf.Abs(direction.x), Mathf.Epsilon),
                limit.y / Mathf.Max(Mathf.Abs(direction.y), Mathf.Epsilon));

            return direction * scale;
        }
    }
}
