using System.Collections.Generic;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Player
{
    // Предмет, который мама несёт. Его рисует отдельная камера поверх готового кадра, как оружие в шутерах,
    // поэтому рядом с мебелью и стенами он не проваливается в них.
    public class PlayerHands : MonoBehaviour
    {
        private const string HeldItemLayer = "HeldItem";

        [SerializeField, Tooltip("Здесь висит предмет, который мама несёт в руках.")] private Transform _carryPoint;
        [SerializeField, Tooltip("Видит только слой HeldItem и включена, только пока в руках есть предмет.")] private Camera _itemCamera;

        private readonly Dictionary<GameObject, int> _worldLayers = new();
        private Transform _item;

        private void Awake()
        {
            _itemCamera.enabled = false;
        }

        public void Take(Transform item)
        {
            int layer = LayerMask.NameToLayer(HeldItemLayer);

            _item = item;

            foreach (Transform part in item.GetComponentsInChildren<Transform>(true))
            {
                _worldLayers[part.gameObject] = part.gameObject.layer;
                part.gameObject.layer = layer;
            }

            ItemMotion.PutInto(item, _carryPoint);
            _itemCamera.enabled = true;
        }

        /// <summary>Сразу перекладывает предмет из рук в точку parent.</summary>
        public void PutInto(Transform parent)
        {
            foreach ((GameObject part, int layer) in _worldLayers)
            {
                part.layer = layer;
            }

            _worldLayers.Clear();
            _itemCamera.enabled = false;
            ItemMotion.PutInto(_item, parent);
            _item = null;
        }
    }
}
