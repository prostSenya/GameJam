using System.Collections.Generic;
using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Места и предметы в сцене, которые нужны эпизоду «Оторванная лапка».
    public class RabbitPawStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Всё, что лежит на столе только в этом эпизоде. До него выключено.")] private GameObject _tableItems;
        [SerializeField, Tooltip("Целый заяц у дочки в руках. Его сменяет заяц с оторванной лапкой.")] private GameObject _wholeRabbit;
        [SerializeField, Tooltip("Посуда, которая занимает место на столе. На время эпизода её убирают.")] private GameObject[] _removedProps = new GameObject[0];

        [Header("Заяц")]
        [SerializeField, Tooltip("Заяц на столе. Объект включён, только пока ждёт игрока.")] private InteractionPoint _interaction;
        [SerializeField] private ThinkPoint _thinkPoint;
        [SerializeField] private TornRabbit _rabbit;
        [SerializeField] private PawSewing _sewing;
        [SerializeField, Tooltip("Здесь, над дочкой, висит звёздочка задачи «Подойти к дочке».")] private Transform _markerPoint;

        [Header("Дочка")]
        [SerializeField, Tooltip("Здесь дочка стоит коленями на стуле.")] private Transform _daughterSeat;
        [SerializeField, Tooltip("Куда дочка слезает со стула. Из нескольких берётся самая далёкая от мамы.")] private Transform[] _daughterStandPoints = new Transform[0];

        [Header("Камера")]
        [SerializeField, Tooltip("В кадре катушки и заяц.")] private Transform _threadView;
        [SerializeField, Tooltip("В кадре разрыв.")] private Transform _sewingView;
        [SerializeField, Tooltip("В кадре шов и шрам на запястье дочки.")] private Transform _scarView;

        public InteractionPoint Interaction => _interaction;
        public ThinkPoint ThinkPoint => _thinkPoint;
        public TornRabbit Rabbit => _rabbit;
        public PawSewing Sewing => _sewing;
        public Transform MarkerPoint => _markerPoint;
        public Transform DaughterSeat => _daughterSeat;
        public IReadOnlyList<Transform> DaughterStandPoints => _daughterStandPoints;
        public Transform ThreadView => _threadView;
        public Transform SewingView => _sewingView;
        public Transform ScarView => _scarView;

        public void ShowTornRabbit()
        {
            _wholeRabbit.SetActive(false);
            _tableItems.SetActive(true);

            foreach (GameObject prop in _removedProps)
            {
                prop.SetActive(false);
            }
        }
    }
}
