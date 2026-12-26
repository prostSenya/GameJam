using System.Collections.Generic;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Места в сцене, которые нужны пряткам.
    public class HideAndSeekStage : MonoBehaviour
    {
        [SerializeField, Tooltip("Поиск начинается, когда мама входит в эту зону.")] private PlayerZone _startZone;
        [SerializeField] private HidingSpot[] _spots = new HidingSpot[0];
        [SerializeField, Tooltip("Сюда дочка убегает играть после находки.")] private Transform _playPoint;

        public PlayerZone StartZone => _startZone;
        public IReadOnlyList<HidingSpot> Spots => _spots;
        public Transform PlayPoint => _playPoint;
    }
}
