using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Game.Scripts.Player
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private InputActionReference _lookAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _sensitivity = 0.1f;
        [SerializeField, Range(0f, 90f)] private float _maxPitch = 80f;

        private IGameHud _hud;
        private float _pitch;

        public bool IsBlocked { get; set; }

        [Inject]
        public void Construct(IGameHud hud)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        private void OnEnable()
        {
            _lookAction.action.Enable();
            SetCursor(PlayerCursor.Locked);
        }

        private void Update()
        {
            if (IsBlocked)
            {
                return;
            }

            // Дельта мыши уже накоплена за кадр, поэтому на deltaTime не умножается.
            Vector2 delta = _lookAction.action.ReadValue<Vector2>() * _sensitivity;

            _pitch = Mathf.Clamp(_pitch - delta.y, -_maxPitch, _maxPitch);
            _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            transform.Rotate(0f, delta.x, 0f);
        }

        private void OnDisable()
        {
            _lookAction.action.Disable();
            SetCursor(PlayerCursor.System);
        }

        public void LookStraight()
        {
            _pitch = 0f;
            _camera.localRotation = Quaternion.identity;
        }

        public UniTask LookAtAsync(Vector3 point, float duration, CancellationToken cancellationToken)
        {
            Vector3 direction = point - _camera.position;
            Vector3 flatDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
            Quaternion startRotation = transform.rotation;
            Quaternion targetRotation = Quaternion.LookRotation(flatDirection);
            float startPitch = _pitch;
            float targetPitch = Mathf.Clamp(-Mathf.Atan2(direction.y, flatDirection.magnitude) * Mathf.Rad2Deg, -_maxPitch, _maxPitch);

            return SmoothTransition.RunAsync(duration, progress =>
            {
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, progress);
                _pitch = Mathf.Lerp(startPitch, targetPitch, progress);
                _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }, cancellationToken);
        }

        public void SetCursor(PlayerCursor cursor)
        {
            if (Cursor.lockState == CursorLockMode.Locked && cursor != PlayerCursor.Locked)
            {
                MousePosition.MoveToCenter();
            }

            Cursor.lockState = cursor switch
            {
                PlayerCursor.Locked => CursorLockMode.Locked,
                PlayerCursor.System => CursorLockMode.None,
                _ => CursorLockMode.Confined,
            };
            Cursor.visible = cursor == PlayerCursor.System;
            _hud.SetPointerVisible(cursor == PlayerCursor.Dot);
        }
    }
}
