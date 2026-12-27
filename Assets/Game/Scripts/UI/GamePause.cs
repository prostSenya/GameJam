using System;
using System.Collections.Generic;
using Game.Scripts.Common;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.UI
{
    // Останавливает время, звук и управление, а потом возвращает всё как было.
    public class GamePause : IGamePause
    {
        private readonly IGameHud _hud;
        private readonly List<InputAction> _disabledActions = new();

        private float _timeScale;
        private CursorLockMode _cursorLock;
        private bool _isCursorVisible;
        private bool _isPointerVisible;

        public bool IsPaused { get; private set; }

        public GamePause(IGameHud hud)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        public void Pause(InputAction allowedAction)
        {
            if (IsPaused)
            {
                return;
            }

            IsPaused = true;
            _timeScale = Time.timeScale;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            DisableActions(allowedAction);
            ShowPointer();
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            IsPaused = false;
            Time.timeScale = _timeScale;
            AudioListener.pause = false;

            foreach (InputAction action in _disabledActions)
            {
                action.Enable();
            }

            _disabledActions.Clear();
            Cursor.lockState = _cursorLock;
            Cursor.visible = _isCursorVisible;
            _hud.SetPointerVisible(_isPointerVisible);
        }

        // У меню свой набор действий, поэтому ползунки продолжают работать.
        private void DisableActions(InputAction allowedAction)
        {
            foreach (InputAction action in allowedAction.actionMap.asset)
            {
                if (action.enabled && action != allowedAction)
                {
                    action.Disable();
                    _disabledActions.Add(action);
                }
            }
        }

        private void ShowPointer()
        {
            _cursorLock = Cursor.lockState;
            _isCursorVisible = Cursor.visible;
            _isPointerVisible = _hud.IsPointerVisible;

            if (_cursorLock == CursorLockMode.Locked)
            {
                MousePosition.MoveToCenter();
            }

            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
            _hud.SetPointerVisible(true);
        }
    }
}
