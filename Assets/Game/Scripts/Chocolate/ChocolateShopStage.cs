using Game.Scripts.Interaction;
using Game.Scripts.Lighting;
using UnityEngine;

namespace Game.Scripts.Chocolate
{
    // Магазин вечером, когда мама пришла за шоколадом.
    public class ChocolateShopStage : MonoBehaviour
    {
        [SerializeField] private ShopLighting _lighting;
        [SerializeField, Tooltip("Пакет, который мама забрала днём. На его месте лежит шоколад.")] private GameObject _order;
        [SerializeField, Tooltip("Плитка на прилавке. Днём выключена.")] private Transform _chocolate;
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит звёздочка над плиткой.")] private Transform _markerPoint;
        [SerializeField, Tooltip("Здесь висит звёздочка, когда плитка уже в руках.")] private Transform _doorMarkerPoint;

        public Transform Chocolate => _chocolate;
        public InteractionPoint Interaction => _interaction;
        public Transform MarkerPoint => _markerPoint;
        public Transform DoorMarkerPoint => _doorMarkerPoint;

        public void ShowEvening()
        {
            _lighting.Apply(LightingStage.Dusk);
            _order.SetActive(false);
            _interaction.gameObject.SetActive(true);
        }
    }
}
