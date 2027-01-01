using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Проверить укрытие можно один раз и только пока идёт поиск. Потом шкаф просто открывается и закрывается.
    public class HidingSpot : MonoBehaviour, IInteractable, IThinkable
    {
        [SerializeField] private HidingPlace _place;
        [SerializeField] private string _prompt;
        [SerializeField] private HidingSpotReveal _reveal;
        [SerializeField] private Transform _daughterPoint;
        [SerializeField, Tooltip("Где дочка стоит после находки. Не указана — там же, где пряталась.")] private Transform _foundPoint;
        [SerializeField, Tooltip("Куда дочка выбирается из укрытия. Из нескольких берётся самая далёкая от мамы.")]
        private Transform[] _exitPoints = new Transform[0];

        private bool _isSearchActive;
        private bool _isThinkingAllowed;
        private bool _isChecked;

        public event Action<HidingSpot> Checked;
        public event Action<HidingSpot> Considered;

        public HidingPlace Place => _place;
        public Transform DaughterPoint => _daughterPoint;
        public Vector3 FoundPosition => _foundPoint != null ? _foundPoint.position : _daughterPoint.position;
        public bool CanInteract => _isChecked ? _reveal.CanToggle : _isSearchActive;
        public bool CanThink => _isSearchActive && _isThinkingAllowed && !_isChecked;
        public string Prompt => _isChecked ? _reveal.TogglePrompt : _prompt;

        /// <param name="isThinkingAllowed">Доступно ли «Задуматься».</param>
        public void StartSearch(bool isThinkingAllowed = true)
        {
            _isSearchActive = true;
            _isThinkingAllowed = isThinkingAllowed;
        }

        /// <summary>Убирает подсказки. Укрытие остаётся непроверенным, если в него не заглянули.</summary>
        public void StopSearch()
        {
            _isSearchActive = false;
        }

        public void EndSearch()
        {
            _isSearchActive = false;
            _isChecked = true;
        }

        public void Interact()
        {
            if (_isChecked)
            {
                _reveal.Toggle();
                return;
            }

            Checked?.Invoke(this);
        }

        public void Think()
        {
            Considered?.Invoke(this);
        }

        public UniTask RevealAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            _isChecked = true;

            return _reveal.PlayAsync(player, cancellationToken);
        }

        public Vector3 GetExitPosition(Vector3 playerPosition)
        {
            return Points.GetFarthest(_exitPoints, playerPosition);
        }
    }
}
