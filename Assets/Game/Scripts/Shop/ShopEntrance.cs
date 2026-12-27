using Game.Scripts.Interaction;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.Shop
{
    // Вход в магазин со стороны улицы.
    public class ShopEntrance : MonoBehaviour
    {
        [SerializeField, Tooltip("Пока мама здесь, она может войти.")] private PlayerZone _zone;
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи.")] private Transform _markerPoint;

        public PlayerZone Zone => _zone;
        public InteractionPoint Interaction => _interaction;
        public Transform MarkerPoint => _markerPoint;
    }
}
