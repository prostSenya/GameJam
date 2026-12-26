using UnityEngine;

namespace Game.Scripts.Player
{
    public class PlayerSpawnPoint : MonoBehaviour
    {
        private const float GizmoRadius = 0.25f;

        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, GizmoRadius);
            Gizmos.DrawRay(transform.position, transform.forward);
        }
    }
}
