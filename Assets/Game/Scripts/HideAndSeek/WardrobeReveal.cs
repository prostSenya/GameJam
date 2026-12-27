using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Common;
using Game.Scripts.Player;
using UnityEngine;
using VContainer;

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

        [Header("Звук")]
        [SerializeField, Tooltip("Пока не указан, шкаф открывается молча.")] private AudioAsset _openSound;
        [SerializeField, Tooltip("Пока не указан, шкаф закрывается молча.")] private AudioAsset _closeSound;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния звука не слышно, метры.")] private float _soundDistance = 12f;

        private IAudioService _audioService;
        private bool _isOpen;
        private bool _isMoving;

        public override bool CanToggle => !_isMoving;
        public override string TogglePrompt => _isOpen ? ClosePrompt : OpenPrompt;

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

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
            PlaySound(isOpen ? _openSound : _closeSound);

            await SmoothTransition.RunAsync(_duration, progress =>
            {
                float angle = Mathf.Lerp(startAngle, targetAngle, progress);

                _leftDoor.localRotation = Quaternion.Euler(0f, angle, 0f);
                _rightDoor.localRotation = Quaternion.Euler(0f, -angle, 0f);
            }, cancellationToken);

            _isMoving = false;
        }

        private void PlaySound(AudioAsset sound)
        {
            if (sound != null)
            {
                _audioService.PlayOneShotAt(sound, _leftDoor.position, _soundDistance);
            }
        }
    }
}
