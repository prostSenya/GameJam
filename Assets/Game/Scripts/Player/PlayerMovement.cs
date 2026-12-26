using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        // Прижимает к полу, чтобы isGrounded не мигал на ровной поверхности.
        private const float GroundedVelocity = -2f;

        [SerializeField] private InputActionReference _moveAction;
        [SerializeField, Min(0f)] private float _speed = 2f;

        private CharacterController _controller;
        private float _verticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            _moveAction.action.Enable();
        }

        private void Update()
        {
            Vector2 input = Vector2.ClampMagnitude(_moveAction.action.ReadValue<Vector2>(), 1f);
            Vector3 velocity = transform.rotation * new Vector3(input.x, 0f, input.y) * _speed;

            _verticalVelocity = _controller.isGrounded
                ? GroundedVelocity
                : _verticalVelocity + Physics.gravity.y * Time.deltaTime;
            velocity.y = _verticalVelocity;

            _controller.Move(velocity * Time.deltaTime);
        }

        private void OnDisable()
        {
            _moveAction.action.Disable();

            // Скорость контроллера хранится до следующего Move, иначе мама шагала бы на месте.
            if (gameObject.activeInHierarchy)
            {
                _controller.Move(Vector3.zero);
            }
        }
    }
}
