using Game.Scripts.Interaction;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    // Места в сцене, которые нужны эпизоду с яблоком.
    public class AppleStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Столешница. Объект включён только пока ждёт игрока.")] private InteractionPoint _worktop;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Пойти готовить».")] private Transform _worktopMarkerPoint;
        [SerializeField, Tooltip("Дочка заговорит, только когда мама стоит здесь.")] private PlayerZone _cookZone;
        [SerializeField] private AppleBoard _board;
        [SerializeField, Tooltip("Здесь дочка ждёт маму у столешницы.")] private Transform _daughterPoint;

        [Header("Диван")]
        [SerializeField, Tooltip("Точка на полу перед диваном.")] private Transform _sofaApproach;
        [SerializeField] private Transform _sofaSeat;
        [SerializeField] private Transform _sofaBowlPoint;

        public InteractionPoint Worktop => _worktop;
        public Transform WorktopMarkerPoint => _worktopMarkerPoint;
        public PlayerZone CookZone => _cookZone;
        public AppleBoard Board => _board;
        public Transform DaughterPoint => _daughterPoint;
        public Transform SofaApproach => _sofaApproach;
        public Transform SofaSeat => _sofaSeat;
        public Transform SofaBowlPoint => _sofaBowlPoint;
    }
}
