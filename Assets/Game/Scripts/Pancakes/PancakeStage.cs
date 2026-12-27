using Game.Scripts.Interaction;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    // Места в сцене, которые нужны эпизоду с блинами.
    public class PancakeStage : MonoBehaviour
    {
        [Header("Тесто")]
        [SerializeField, Tooltip("Столешница. Объект включён, только пока ждёт игрока.")] private InteractionPoint _worktop;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Замесить тесто».")] private Transform _worktopMarkerPoint;
        [SerializeField] private DoughTable _table;

        [Header("Плита")]
        [SerializeField, Tooltip("Плита. Объект включён, только пока ждёт игрока.")] private InteractionPoint _stove;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Пожарить три блина».")] private Transform _stoveMarkerPoint;
        [SerializeField] private FryingPan _pan;

        [Header("Записка")]
        [SerializeField, Tooltip("Лежит на обеденном столе.")] private KitchenNote _note;

        [Header("Входная дверь")]
        [SerializeField, Tooltip("Точка на полу перед диваном. Отсюда дочка бежит к двери.")] private Transform _sofaApproach;
        [SerializeField, Tooltip("Здесь дочка ждёт маму. Смотрит туда же, куда точка.")] private Transform _daughterPoint;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Сходить за заказом».")] private Transform _entranceMarkerPoint;
        [SerializeField, Tooltip("Мама дошла до двери, звёздочка больше не нужна.")] private PlayerZone _entranceZone;

        public InteractionPoint Worktop => _worktop;
        public Transform WorktopMarkerPoint => _worktopMarkerPoint;
        public DoughTable Table => _table;
        public InteractionPoint Stove => _stove;
        public Transform StoveMarkerPoint => _stoveMarkerPoint;
        public FryingPan Pan => _pan;
        public KitchenNote Note => _note;
        public Transform SofaApproach => _sofaApproach;
        public Transform DaughterPoint => _daughterPoint;
        public Transform EntranceMarkerPoint => _entranceMarkerPoint;
        public PlayerZone EntranceZone => _entranceZone;
    }
}
