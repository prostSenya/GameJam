using System.Collections.Generic;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    // Места в сцене, которые нужны эпизоду с яблоком.
    public class AppleStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Когда мама входит сюда, прибегает дочка.")] private PlayerZone _cookZone;
        [SerializeField] private AppleBoard _board;
        [SerializeField, Tooltip("Дочка встаёт в самую далёкую от мамы.")] private Transform[] _daughterPoints = new Transform[0];

        [Header("Диван")]
        [SerializeField, Tooltip("Точка на полу перед диваном.")] private Transform _sofaApproach;
        [SerializeField] private Transform _sofaSeat;
        [SerializeField] private Transform _sofaBowlPoint;

        public PlayerZone CookZone => _cookZone;
        public AppleBoard Board => _board;
        public IReadOnlyList<Transform> DaughterPoints => _daughterPoints;
        public Transform SofaApproach => _sofaApproach;
        public Transform SofaSeat => _sofaSeat;
        public Transform SofaBowlPoint => _sofaBowlPoint;
    }
}
