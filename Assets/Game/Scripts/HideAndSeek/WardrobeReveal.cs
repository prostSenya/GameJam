using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    public class WardrobeReveal : HidingSpotReveal
    {
        private const string OpenPrompt = "Открыть шкаф";
        private const string ClosePrompt = "Закрыть шкаф";

        [SerializeField] private Transform _leftDoor;
        [SerializeField] private Transform _rightDoor;
        [SerializeField, Range(0f, 180f)] private float _openAngle = 110f;
        [SerializeField, Min(0.01f)] private float _duration = 0.7f;

        private bool _isOpen;
        private bool _isMoving;

        public override bool CanToggle => !_isMoving;
        public override string TogglePrompt => _isOpen ? ClosePrompt : OpenPrompt;

        public override UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            return SetOpenAsync(true, cancellationToken);
        }

        public override void Toggle()
        {
            SetOpenAsync(!_isOpen, destroyCancellationToken).Forget();
        }

        private async UniTask SetOpenAsync(bool isOpen, CancellationToken cancellationToken)
        {
            float startAngle = _isOpen ? _openAngle : 0f;
            float targetAngle = isOpen ? _openAngle : 0f;

            _isOpen = isOpen;
            _isMoving = true;

            await SmoothTransition.RunAsync(_duration, progress =>
            {
                float angle = Mathf.Lerp(startAngle, targetAngle, progress);

                _leftDoor.localRotation = Quaternion.Euler(0f, angle, 0f);
                _rightDoor.localRotation = Quaternion.Euler(0f, -angle, 0f);
            }, cancellationToken);

            _isMoving = false;
        }
    }
}
