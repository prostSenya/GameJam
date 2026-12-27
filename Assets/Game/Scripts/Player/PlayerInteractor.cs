using System;
using Game.Scripts.Interaction;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Game.Scripts.Player
{
    // Пока компонент включён, на экране есть прицел и подсказки E и Q у доступного предмета.
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private InputActionReference _interactAction;
        [SerializeField] private InputActionReference _thinkAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _maxDistance = 2f;

        private IGameHud _hud;
        private Component _focus;
        private string _shownPrompt;
        private bool _isThinkPromptShown;

        /// <summary>Доступный предмет под прицелом или null.</summary>
        public IInteractable Target { get; private set; }

        public float MaxDistance => _maxDistance;

        [Inject]
        public void Construct(IGameHud hud)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        private void OnEnable()
        {
            _interactAction.action.Enable();
            _thinkAction.action.Enable();
            _hud.SetCrosshairVisible(true);
        }

        private void Update()
        {
            Component aimed = _focus != null ? _focus : FindAimed();
            IThinkable thinkable = FindThinkable(aimed);

            Target = FindInteractable(aimed);
            UpdatePrompt(Target?.Prompt);
            UpdateThinkPrompt(thinkable != null);

            // В ассете на Interact стоит Hold, а действие должно выполняться сразу по нажатию.
            if (Target != null && _interactAction.action.WasPressedThisFrame())
            {
                Target.Interact();
            }
            else if (thinkable != null && _thinkAction.action.WasPressedThisFrame())
            {
                thinkable.Think();
            }
        }

        private void OnDisable()
        {
            _interactAction.action.Disable();
            _thinkAction.action.Disable();
            _hud.SetCrosshairVisible(false);
            UpdatePrompt(null);
            UpdateThinkPrompt(false);
            Target = null;
        }

        /// <summary>Подсказки этого объекта доступны при любом направлении взгляда. Null возвращает обычный прицел.</summary>
        public void SetFocus(Component focus)
        {
            _focus = focus;
        }

        private static IInteractable FindInteractable(Component aimed)
        {
            IInteractable interactable = aimed != null ? aimed.GetComponentInParent<IInteractable>() : null;

            return interactable != null && interactable.CanInteract ? interactable : null;
        }

        private static IThinkable FindThinkable(Component aimed)
        {
            IThinkable thinkable = aimed != null ? aimed.GetComponentInParent<IThinkable>() : null;

            return thinkable != null && thinkable.CanThink ? thinkable : null;
        }

        private Component FindAimed()
        {
            // Движущаяся створка становится триггером, поэтому триггеры учитываются.
            bool isHit = Physics.Raycast(_camera.position, _camera.forward, out RaycastHit hit, _maxDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

            return isHit ? hit.collider : null;
        }

        private void UpdatePrompt(string prompt)
        {
            if (_shownPrompt == prompt)
            {
                return;
            }

            _shownPrompt = prompt;

            if (prompt == null)
            {
                _hud.HidePrompt();
            }
            else
            {
                _hud.ShowPrompt(prompt);
            }
        }

        private void UpdateThinkPrompt(bool isVisible)
        {
            if (_isThinkPromptShown == isVisible)
            {
                return;
            }

            _isThinkPromptShown = isVisible;

            if (isVisible)
            {
                _hud.ShowThinkPrompt();
            }
            else
            {
                _hud.HideThinkPrompt();
            }
        }
    }
}
