using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Evening
{
    public class TrashBin : MonoBehaviour
    {
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Точка внутри бака. Сюда улетает мешок.")] private Transform _bagPoint;

        public InteractionPoint Interaction => _interaction;
        public Transform BagPoint => _bagPoint;
    }
}
