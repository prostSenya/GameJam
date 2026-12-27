using Game.Scripts.Highlighting;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Катушка на столе. Одну из них игрок выбирает мышью.
    public class ThreadSpool : MonoBehaviour
    {
        [SerializeField] private ThreadColor _color;
        [SerializeField, Tooltip("Материал нитки на игле и в стежках.")] private Material _threadMaterial;
        [SerializeField, Tooltip("Лежит в слое Ignore Raycast, чтобы не мешать взаимодействию по E.")] private Collider _clickArea;
        [SerializeField] private Highlight _highlight;

        public ThreadColor Color => _color;
        public Material ThreadMaterial => _threadMaterial;
        public Collider ClickArea => _clickArea;
        public Highlight Highlight => _highlight;
    }
}
