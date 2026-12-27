using UnityEngine.InputSystem;

namespace Game.Scripts.UI
{
    public interface IGamePause
    {
        bool IsPaused { get; }

        /// <param name="allowedAction">Единственное действие игры, которое работает на паузе.</param>
        void Pause(InputAction allowedAction);
        void Resume();
    }
}
