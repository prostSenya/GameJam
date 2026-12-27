using UnityEngine;

namespace Game.Scripts.Player
{
    // Всё, что сценариям нужно знать о маме и чем в ней можно управлять.
    public class PlayerCharacter : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _movement;
        [SerializeField] private PlayerLook _look;
        [SerializeField] private PlayerInteractor _interactor;
        [SerializeField] private PlayerCamera _playerCamera;
        [SerializeField, Tooltip("Тело без головы, которое игрок видит, глядя вниз.")] private Renderer _visibleBody;
        [SerializeField, Tooltip("Здесь висит предмет, который мама несёт в руках.")] private Transform _carryPoint;

        public Vector3 Position => transform.position;
        public bool IsWalking => _movement.IsWalking;
        public float ReachDistance => _interactor.MaxDistance;
        public PlayerCamera Camera => _playerCamera;
        public Transform CarryPoint => _carryPoint;

        /// <summary>Ходьба и взаимодействие с предметами. Обзор не меняется.</summary>
        public void SetControlEnabled(bool isEnabled)
        {
            _movement.enabled = isEnabled;
            _interactor.enabled = isEnabled;
        }

        /// <summary>Только ходьба. Подсказки и взаимодействие не меняются.</summary>
        public void SetMovementEnabled(bool isEnabled)
        {
            _movement.enabled = isEnabled;
        }

        public void SetLookEnabled(bool isEnabled)
        {
            _look.IsBlocked = !isEnabled;
        }

        /// <summary>Подсказки объекта доступны при любом направлении взгляда. Null возвращает обычный прицел.</summary>
        public void SetFocus(Component focus)
        {
            _interactor.SetFocus(focus);
        }

        /// <summary>Мгновенно переставляет маму. Взгляд направлен прямо перед ней.</summary>
        public void Teleport(Transform point)
        {
            _movement.Teleport(point.position, point.rotation);
            _look.LookStraight();
        }

        /// <summary>На крупном плане обзора нет, тело не мешает камере.</summary>
        public void SetCloseUp(bool isCloseUp)
        {
            _look.IsBlocked = isCloseUp;
            _visibleBody.enabled = !isCloseUp;
        }

        public void SetCursor(PlayerCursor cursor)
        {
            _look.SetCursor(cursor);
        }
    }
}
