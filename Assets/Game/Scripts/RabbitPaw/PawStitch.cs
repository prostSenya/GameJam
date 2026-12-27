using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Один стежок между проколом на теле зайца и проколом на лапке. Лежит внутри модели и двигается вместе с ней.
    public class PawStitch : MonoBehaviour
    {
        [SerializeField, Tooltip("Прокол на теле.")] private Transform _bodyHole;
        [SerializeField, Tooltip("Прокол на лапке. Двигается вместе с ней.")] private Transform _pawHole;
        [SerializeField, Tooltip("Нитка длиной 1 вдоль Z, середина в начале координат, выпуклая сторона по Y.")] private Renderer _thread;

        private void Awake()
        {
            Hide();
        }

        public void SetMaterial(Material material)
        {
            _thread.sharedMaterial = material;
        }

        public void Hide()
        {
            _thread.enabled = false;
        }

        /// <summary>Нить тянется от прокола, с которого начат стежок, к игле.</summary>
        /// <param name="isFromPaw">Стежок начат со стороны лапки.</param>
        public void StretchTo(Vector3 needlePosition, bool isFromPaw)
        {
            Stretch(isFromPaw ? _pawHole.position : _bodyHole.position, needlePosition);
        }

        /// <summary>Закреплённая нить соединяет оба прокола.</summary>
        public void Fasten()
        {
            Stretch(_bodyHole.position, _pawHole.position);
        }

        private void Stretch(Vector3 from, Vector3 to)
        {
            Transform thread = _thread.transform;
            Vector3 start = transform.InverseTransformPoint(from);
            Vector3 end = transform.InverseTransformPoint(to);
            Vector3 direction = end - start;

            _thread.enabled = direction != Vector3.zero;

            if (!_thread.enabled)
            {
                return;
            }

            thread.SetLocalPositionAndRotation((start + end) * 0.5f, Quaternion.LookRotation(direction, Vector3.up));
            thread.localScale = new Vector3(1f, 1f, direction.magnitude);
        }
    }
}
