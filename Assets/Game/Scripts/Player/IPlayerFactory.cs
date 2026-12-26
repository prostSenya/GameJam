using UnityEngine;

namespace Game.Scripts.Player
{
    public interface IPlayerFactory
    {
        PlayerCharacter Create(Vector3 position, Quaternion rotation);
    }
}
