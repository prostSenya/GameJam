using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Показывает игроку, что внутри укрытия.
    public abstract class HidingSpotReveal : MonoBehaviour
    {
        public abstract UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken);
    }
}
