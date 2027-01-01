using System;
using Game.Scripts.Audio;
using Game.Scripts.Interaction;
using UnityEngine;
using VContainer;

namespace Game.Scripts.Doors
{
    public class Door : MonoBehaviour, IInteractable
    {
        private const string OpenPrompt = "Открыть дверь";
        private const string ClosePrompt = "Закрыть дверь";

        [SerializeField] private Transform _leaf;
        [SerializeField] private Collider _leafCollider;
        [SerializeField] private float _openAngle = 90f;
        [SerializeField, Min(0.01f)] private float _duration = 0.6f;
        [SerializeField] private bool _isLocked;

        [Header("Звук")]
        [SerializeField, Tooltip("Пока не указан, дверь открывается молча.")] private AudioAsset _openSound;
        [SerializeField, Tooltip("Пока не указан, дверь закрывается молча.")] private AudioAsset _closeSound;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния звука не слышно, метры.")] private float _soundDistance = 12f;

        private IAudioService _audioService;
        private float _progress;

        public bool IsOpen { get; private set; }
        public bool IsMoving => enabled;
        public bool CanInteract => !_isLocked;
        public string Prompt => IsOpen ? ClosePrompt : OpenPrompt;

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

        private void Awake()
        {
            enabled = false;
        }

        private void Update()
        {
            float target = IsOpen ? 1f : 0f;

            _progress = Mathf.MoveTowards(_progress, target, Time.deltaTime / _duration);
            _leaf.localRotation = Quaternion.Euler(0f, _openAngle * Mathf.SmoothStep(0f, 1f, _progress), 0f);

            if (Mathf.Approximately(_progress, target))
            {
                SetMoving(false);
            }
        }

        public void Interact()
        {
            Toggle();
        }

        public void Open()
        {
            if (!IsOpen)
            {
                Toggle();
            }
        }

        public void Close()
        {
            if (IsOpen)
            {
                Toggle();
            }
        }

        /// <summary>Закрывает без анимации, пока игрок этого не видит.</summary>
        public void CloseImmediately()
        {
            IsOpen = false;
            _progress = 0f;
            _leaf.localRotation = Quaternion.identity;
            SetMoving(false);
        }

        public void SetLocked(bool isLocked)
        {
            _isLocked = isLocked;
        }

        private void Toggle()
        {
            if (_isLocked)
            {
                return;
            }

            IsOpen = !IsOpen;
            SetMoving(true);
            PlaySound(IsOpen ? _openSound : _closeSound);
        }

        private void PlaySound(AudioAsset sound)
        {
            if (sound != null)
            {
                _audioService.PlayOneShotAt(sound, _leafCollider.bounds.center, _soundDistance);
            }
        }

        private void SetMoving(bool isMoving)
        {
            // Движущаяся створка не толкает игрока, но остаётся видимой для Raycast.
            _leafCollider.isTrigger = isMoving;
            enabled = isMoving;
        }
    }
}
