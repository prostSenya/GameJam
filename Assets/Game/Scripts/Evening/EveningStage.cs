using Game.Scripts.Interaction;
using Game.Scripts.Lighting;
using UnityEngine;

namespace Game.Scripts.Evening
{
    // То, что меняется дома, когда мама с дочкой вернулись из магазина.
    public class EveningStage : MonoBehaviour
    {
        [SerializeField] private HomeLighting _lighting;
        [SerializeField, Tooltip("Здесь дочка сидит перед телевизором.")] private Transform _sofaSeat;
        [SerializeField, Tooltip("Заяц у дочки на коленях. Днём выключен.")] private GameObject _rabbit;
        [SerializeField, Tooltip("Миска и яблоки, которые мама днём уже использовала. Вечером их нет на столешнице.")] private GameObject[] _usedProps = new GameObject[0];

        [Header("Мусор")]
        [SerializeField, Tooltip("Мешок в прихожей. Днём выключен.")] private InteractionPoint _trash;
        [SerializeField, Tooltip("Здесь висит звёздочка, пока мешок не взяли.")] private Transform _trashMarkerPoint;
        [SerializeField, Tooltip("Сам мешок, который мама берёт в руки.")] private Transform _trashBag;
        [SerializeField, Tooltip("Здесь висит звёздочка, когда мешок уже в руках.")] private Transform _entranceMarkerPoint;

        [Header("После улицы")]
        [SerializeField, Tooltip("Здесь мама стоит, когда вернулась домой с улицы.")] private Transform _entrancePoint;

        public Transform SofaSeat => _sofaSeat;
        public InteractionPoint Trash => _trash;
        public Transform TrashMarkerPoint => _trashMarkerPoint;
        public Transform TrashBag => _trashBag;
        public Transform EntranceMarkerPoint => _entranceMarkerPoint;
        public Transform EntrancePoint => _entrancePoint;

        public void ShowEvening(bool hasTrash)
        {
            _lighting.Apply(LightingStage.Dusk);
            _rabbit.SetActive(true);
            _trash.gameObject.SetActive(hasTrash);

            foreach (GameObject prop in _usedProps)
            {
                prop.SetActive(false);
            }
        }
    }
}
