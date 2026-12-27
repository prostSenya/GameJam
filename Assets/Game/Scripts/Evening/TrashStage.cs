using System.Collections.Generic;
using Game.Scripts.Lighting;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.Evening
{
    // Улица, по которой мама в сумерках несёт мусор.
    public class TrashStage : MonoBehaviour
    {
        [SerializeField] private StreetLighting _lighting;
        [SerializeField, Tooltip("Мешок, с которым мама вышла из дома. Днём выключен.")] private Transform _trashBag;
        [SerializeField, Tooltip("Мешок можно выбросить в любой из них.")] private TrashBin[] _bins = new TrashBin[0];
        [SerializeField, Tooltip("Здесь висит звёздочка, пока мешок не выброшен.")] private Transform _binsMarkerPoint;
        [SerializeField] private Entrance _homeEntrance;

        public Transform TrashBag => _trashBag;
        public IReadOnlyList<TrashBin> Bins => _bins;
        public Transform BinsMarkerPoint => _binsMarkerPoint;
        public Entrance HomeEntrance => _homeEntrance;

        public void ShowDusk()
        {
            _lighting.Apply(LightingStage.Dusk);
            _trashBag.gameObject.SetActive(true);
        }
    }
}
