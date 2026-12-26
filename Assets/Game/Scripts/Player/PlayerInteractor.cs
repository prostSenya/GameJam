using System;
using Game.Scripts.Interaction;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Game.Scripts.Player
{
    // Пока компонент включён, на экране есть прицел и подсказка у доступного предмета.
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private InputActionReference _interactAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _maxDistance = 2f;

        private IGameHud _hud;
        private string _shownPrompt;

        /// <summary>Доступный предмет под прицелом или null.</summary>
        public IInteractable Target { get; private set; }

        [Inject]
        public void Construct(IGameHud hud)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        private void OnEnable()
        {
            _interactAction.action.Enable();
            _hud.SetCrosshairVisible(true);
        }

        private void Update()
        {
            Target = FindTarget();
            UpdatePrompt(Target?.Prompt);

            // В ассете на Interact стоит Hold, а действие должно выполняться сразу по нажатию.
            if (Target != null && _interactAction.action.WasPressedThisFrame())
            {
                Target.Interact();
            }
        }

        private void OnDisable()
        {
            _interactAction.action.Disable();
            _hud.SetCrosshairVisible(false);
            UpdatePrompt(null);
            Target = null;
        }

        private IInteractable FindTarget()
        {
            // Движущаяся створка становится триггером, поэтому триггеры учитываются.
            if (!Physics.Raycast(_camera.position, _camera.forward, out RaycastHit hit, _maxDistance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                return null;
            }

            IInteractable target = hit.collider.GetComponentInParent<IInteractable>();

            return target != null && target.CanInteract ? target : null;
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
    }
}
