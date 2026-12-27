using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Common
{
    // Мышь на крупном плане: клики по предметам и положение над плоскостью.
    public class ScenePointer : MonoBehaviour
    {
        private const float RayDistance = 5f;

        [SerializeField] private InputActionReference _pointAction;
        [SerializeField] private InputActionReference _pressAction;

        public bool IsPressed => _pressAction.action.IsPressed();

        private void OnEnable()
        {
            _pointAction.action.Enable();
            _pressAction.action.Enable();
        }

        private void OnDisable()
        {
            _pointAction.action.Disable();
            _pressAction.action.Disable();
        }

        /// <summary>Мышь наведена на area. Предметы перед ней не мешают.</summary>
        public bool IsPointedAt(Collider area, Camera view)
        {
            return area.Raycast(GetRay(view), out _, RayDistance);
        }

        /// <summary>В этом кадре нажали на area. Предметы перед ней не мешают.</summary>
        public bool IsClicked(Collider area, Camera view)
        {
            return _pressAction.action.WasPressedThisFrame() && IsPointedAt(area, view);
        }

        public UniTask WaitForClickAsync(Collider area, Camera view, CancellationToken cancellationToken)
        {
            return UniTask.WaitUntil(() => IsClicked(area, view), cancellationToken: cancellationToken);
        }

        public bool TryGetPoint(Plane plane, Camera view, out Vector3 point)
        {
            Ray ray = GetRay(view);
            bool isHit = plane.Raycast(ray, out float distance);

            point = ray.GetPoint(distance);

            return isHit;
        }

        private Ray GetRay(Camera view)
        {
            return view.ScreenPointToRay(_pointAction.action.ReadValue<Vector2>());
        }
    }
}
