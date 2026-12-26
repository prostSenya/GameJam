using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.Infrastructure.StaticData
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game/Static Data/Player Config", order = 1)]
    public class PlayerConfig : ScriptableObject
    {
        [SerializeField] private PlayerCharacter _prefab;

        public PlayerCharacter Prefab => _prefab;
    }
}
