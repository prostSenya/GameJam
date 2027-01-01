using UnityEngine;

namespace Game.Scripts.Daughters
{
    [CreateAssetMenu(fileName = "DaughterConfig", menuName = "Game/Static Data/Daughter Config", order = 2)]
    public class DaughterConfig : ScriptableObject
    {
        [SerializeField] private Daughter _prefab;
        [SerializeField, Min(0.1f), Tooltip("Расстояние между мамой и дочкой, когда они идут рядом.")]
        private float _companionDistance = 0.6f;

        public Daughter Prefab => _prefab;
        public float CompanionDistance => _companionDistance;
    }
}
