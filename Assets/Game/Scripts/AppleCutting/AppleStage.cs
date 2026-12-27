using System.Collections.Generic;
using Game.Scripts.Interaction;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    // Места в сцене, которые нужны эпизоду с яблоком.
    public class AppleStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Столешница. По E прибегает дочка. Объект включён только пока ждёт игрока.")] private InteractionPoint _worktop;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Пойти готовить».")] private Transform _worktopMarkerPoint;
        [SerializeField, Tooltip("Дочка заговорит, только когда мама стоит здесь.")] private PlayerZone _cookZone;
        [SerializeField] private AppleBoard _board;
        [SerializeField, Tooltip("Дочка встаёт в самую далёкую от мамы.")] private Transform[] _daughterPoints = new Transform[0];

        [Header("Диван")]
        [SerializeField, Tooltip("Точка на полу перед диваном.")] private Transform _sofaApproach;
        [SerializeField] private Transform _sofaSeat;
        [SerializeField] private Transform _sofaBowlPoint;

        public InteractionPoint Worktop => _worktop;
        public Transform WorktopMarkerPoint => _worktopMarkerPoint;
        public PlayerZone CookZone => _cookZone;
        public AppleBoard Board => _board;
        public IReadOnlyList<Transform> DaughterPoints => _daughterPoints;
        public Transform SofaApproach => _sofaApproach;
        public Transform SofaSeat => _sofaSeat;
        public Transform SofaBowlPoint => _sofaBowlPoint;
    }
}
