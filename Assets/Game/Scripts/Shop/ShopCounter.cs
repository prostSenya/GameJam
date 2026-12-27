using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Shop
{
    // Прилавок, за которым продавщица отдаёт заказ.
    public class ShopCounter : MonoBehaviour
    {
        [SerializeField] private InteractionPoint _saleswoman;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи.")] private Transform _markerPoint;
        [SerializeField, Tooltip("Собранный пакет с запиской.")] private Transform _order;

        public InteractionPoint Saleswoman => _saleswoman;
        public Transform MarkerPoint => _markerPoint;
        public Transform Order => _order;
    }
}
