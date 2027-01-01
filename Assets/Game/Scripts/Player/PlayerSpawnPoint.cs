using UnityEngine;

namespace Game.Scripts.Player
{
    public class PlayerSpawnPoint : MonoBehaviour
    {
        private const float GizmoRadius = 0.25f;

        [SerializeField, Tooltip("Включить в камере мамы постэффекты из Volume этой сцены.")] private bool _hasPostProcessing;

        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;
        public bool HasPostProcessing => _hasPostProcessing;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, GizmoRadius);
            Gizmos.DrawRay(transform.position, transform.forward);
        }
    }
}
