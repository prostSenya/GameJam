using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Daughters;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Каждое укрытие можно проверить один раз и только пока идёт поиск.
    public class HidingSpot : MonoBehaviour, IInteractable
    {
        [SerializeField] private HidingPlace _place;
        [SerializeField] private string _prompt;
        [SerializeField] private HidingSpotReveal _reveal;
        [SerializeField] private Transform _daughterPoint;
        [SerializeField] private DaughterPose _daughterPose;
        [SerializeField, Tooltip("Куда дочка выбирается из укрытия. Из нескольких берётся самая далёкая от мамы.")]
        private Transform[] _exitPoints = new Transform[0];

        private bool _isSearchActive;
        private bool _isChecked;

        public event Action<HidingSpot> Checked;

        public HidingPlace Place => _place;
        public Transform DaughterPoint => _daughterPoint;
        public DaughterPose DaughterPose => _daughterPose;
        public bool CanInteract => _isSearchActive && !_isChecked;
        public string Prompt => _prompt;

        public void SetSearchActive(bool isActive)
        {
            _isSearchActive = isActive;
        }

        public void Interact()
        {
            _isChecked = true;
            Checked?.Invoke(this);
        }

        public UniTask RevealAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            return _reveal.PlayAsync(player, cancellationToken);
        }

        public Vector3 GetExitPosition(Vector3 playerPosition)
        {
            return Points.GetFarthest(_exitPoints, playerPosition);
        }
    }
}
