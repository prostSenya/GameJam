using Game.Scripts.Doors;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Player
{
    public class PlayerDoorOpener : MonoBehaviour
    {
        [SerializeField] private InputActionReference _interactAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _maxDistance = 2f;

        private void OnEnable()
        {
            _interactAction.action.Enable();
        }

        private void Update()
        {
            // В ассете на Interact стоит Hold, а дверь должна открываться сразу по нажатию.
            if (_interactAction.action.WasPressedThisFrame())
            {
                TryToggleDoor();
            }
        }

        private void OnDisable()
        {
            _interactAction.action.Disable();
        }

        private void TryToggleDoor()
        {
            // Движущаяся створка становится триггером, поэтому триггеры учитываются.
            if (!Physics.Raycast(_camera.position, _camera.forward, out RaycastHit hit, _maxDistance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                return;
            }

            Door door = hit.collider.GetComponentInParent<Door>();

            if (door != null)
            {
                door.Toggle();
            }
        }
    }
}
