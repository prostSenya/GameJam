using System;
using UnityEngine;
using VContainer;

namespace Game.Scripts.Audio
{
    // Постоянный звук предмета, например мультфильм из телевизора. Объект должен быть в autoInjectGameObjects сцены.
    [RequireComponent(typeof(AudioSource))]
    public class LoopingSound : MonoBehaviour
    {
        [SerializeField, Tooltip("Пока не указан, предмет молчит.")] private AudioAsset _asset;
        [SerializeField] private AudioSource _source;
        [SerializeField, Tooltip("Не замолкает, пока открыты настройки.")] private bool _isPlayingOnPause;

        private IAudioService _audioService;

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

        private void Start()
        {
            if (_asset == null || !_asset.HasClips)
            {
                return;
            }

            _audioService.Attach(_source, _asset);
            _source.ignoreListenerPause = _isPlayingOnPause;
            _source.loop = true;
            _source.Play();
        }
    }
}
