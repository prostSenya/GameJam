using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Highlighting
{
    // Лежит на объекте с IInteractable. Без IInteractable подсветкой управляет другой скрипт.
    public class Highlight : MonoBehaviour
    {
        [SerializeField, Tooltip("Что обводить контуром.")] private Renderer[] _renderers = new Renderer[0];

        private IInteractable _interactable;
        private HighlightState _state;

        /// <summary>Есть ли в сцене хоть один подсвеченный предмет. Если нет, проход рендера пропускается.</summary>
        public static bool IsAnyActive => ActiveCount > 0;

        public bool IsAvailable => _interactable != null && _interactable.CanInteract;

        private static int ActiveCount { get; set; }

        private void Awake()
        {
            _interactable = GetComponent<IInteractable>();
        }

        private void OnDisable()
        {
            SetState(HighlightState.None);
        }

        public void SetState(HighlightState state)
        {
            if (_state == state)
            {
                return;
            }

            if (_state == HighlightState.None)
            {
                ActiveCount++;
            }
            else if (state == HighlightState.None)
            {
                ActiveCount--;
            }

            _state = state;
            ApplyLayers();
        }

        private void ApplyLayers()
        {
            uint layer = _state switch
            {
                HighlightState.Nearby => HighlightLayers.Nearby,
                HighlightState.Aimed => HighlightLayers.Aimed,
                HighlightState.Strong => HighlightLayers.Strong,
                _ => 0u,
            };

            foreach (Renderer target in _renderers)
            {
                // При выгрузке сцены предмет мог исчезнуть раньше подсветки.
                if (target != null)
                {
                    target.renderingLayerMask = target.renderingLayerMask & ~HighlightLayers.All | layer;
                }
            }
        }
    }
}
