using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Показывает игроку, что внутри укрытия.
    public abstract class HidingSpotReveal : MonoBehaviour
    {
        /// <summary>Можно ли закрывать и открывать укрытие после проверки.</summary>
        public virtual bool CanToggle => false;
        public virtual string TogglePrompt => string.Empty;

        public abstract UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken);

        public virtual void Toggle()
        {
        }
    }
}
