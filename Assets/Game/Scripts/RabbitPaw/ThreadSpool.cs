using Game.Scripts.Daughters;
using Game.Scripts.Highlighting;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Катушка на столе. Одну из них игрок выбирает мышью.
    public class ThreadSpool : MonoBehaviour
    {
        [SerializeField] private ThreadColor _color;
        [SerializeField, Tooltip("Материал нитки на игле и в стежках.")] private Material _threadMaterial;
        [SerializeField, Tooltip("Так дочка показывает на эту катушку.")] private DaughterPose _pointingPose;
        [SerializeField, Tooltip("Лежит в слое Ignore Raycast, чтобы не мешать взаимодействию по E.")] private Collider _clickArea;
        [SerializeField, Tooltip("Подсвечивает только дерево, чтобы не менять цвет ниток.")] private Highlight _highlight;

        public ThreadColor Color => _color;
        public Material ThreadMaterial => _threadMaterial;
        public DaughterPose PointingPose => _pointingPose;
        public Collider ClickArea => _clickArea;
        public Highlight Highlight => _highlight;
    }
}
