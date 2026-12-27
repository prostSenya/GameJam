using System.Collections.Generic;
using Game.Scripts.Audio;
using Game.Scripts.Doors;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Места в сцене, которые нужны пряткам.
    public class HideAndSeekStage : MonoBehaviour
    {
        [Header("Считалочка")]
        [SerializeField, Tooltip("Мама считает здесь, лицом к закрытой двери спальни.")] private Transform _countPoint;
        [SerializeField] private Door _bedroomDoor;
        [SerializeField, Tooltip("Шаги дочки, пока мама считает.")] private MovingSound _runSteps;

        [Header("Поиск")]
        [SerializeField, Tooltip("Поиск начинается, когда мама входит в эту зону.")] private PlayerZone _startZone;
        [SerializeField] private HidingSpot[] _spots = new HidingSpot[0];
        [SerializeField, Tooltip("Здесь прячется дочка. Остальные укрытия пустые.")] private HidingSpot _daughterSpot;

        [Header("Туалет, куда дочка убегает после находки")]
        [SerializeField] private Transform _bathroomPoint;
        [SerializeField] private Door _bathroomDoor;
        [SerializeField, Tooltip("Пока мама внутри, дочка не запирает дверь.")] private PlayerZone _bathroomZone;

        public Transform CountPoint => _countPoint;
        public Door BedroomDoor => _bedroomDoor;
        public MovingSound RunSteps => _runSteps;
        public PlayerZone StartZone => _startZone;
        public IReadOnlyList<HidingSpot> Spots => _spots;
        public HidingSpot DaughterSpot => _daughterSpot;
        public Transform BathroomPoint => _bathroomPoint;
        public Door BathroomDoor => _bathroomDoor;
        public PlayerZone BathroomZone => _bathroomZone;
    }
}
