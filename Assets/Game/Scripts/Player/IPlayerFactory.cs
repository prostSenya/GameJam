using UnityEngine;

namespace Game.Scripts.Player
{
    public interface IPlayerFactory
    {
        GameObject Create(Vector3 position, Quaternion rotation);
    }
}
