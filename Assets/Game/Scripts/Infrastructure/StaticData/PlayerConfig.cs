using UnityEngine;

namespace Game.Scripts.Infrastructure.StaticData
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game/Static Data/Player Config", order = 1)]
    public class PlayerConfig : ScriptableObject
    {
        [SerializeField] private GameObject _prefab;

        public GameObject Prefab => _prefab;
    }
}
