using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Chocolate
{
    // Места в доме, которые нужны прощанию перед дорогой за шоколадом.
    public class FarewellStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Здесь дочка ждёт маму у входной двери. Смотрит туда же, куда точка.")] private Transform _daughterPoint;
        [SerializeField, Tooltip("Область вокруг дочки. Объект включён, только пока ждёт игрока.")] private InteractionPoint _interaction;
        [SerializeField] private ThinkPoint _thinkPoint;
        [SerializeField, Tooltip("Здесь висит звёздочка, когда прощание позади.")] private Transform _doorMarkerPoint;

        public Transform DaughterPoint => _daughterPoint;
        public InteractionPoint Interaction => _interaction;
        public ThinkPoint ThinkPoint => _thinkPoint;
        public Transform DoorMarkerPoint => _doorMarkerPoint;
    }
}
