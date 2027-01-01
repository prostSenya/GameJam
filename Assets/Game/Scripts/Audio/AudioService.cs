using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Scripts.Audio
{
    public class AudioService : IAudioService
    {
        private const float DestroyDelayPadding = 0.1f;
        
        private readonly IAudioVolumes _volumes;
        private readonly GameObject _audioRoot;
        private readonly List<(AudioSource Source, AudioAsset Asset)> _sources = new();

        private AudioSource _musicSource;
        private AudioAsset _currentMusicAsset;
        private bool _isMuted;
        
        public AudioService(IAudioVolumes volumes)
        {
            _volumes = volumes ?? throw new ArgumentNullException(nameof(volumes));
            _audioRoot = new GameObject(nameof(AudioService));
            Object.DontDestroyOnLoad(_audioRoot);

            _volumes.Changed += ApplyVolumes;
            ApplyVolumes();
        }

        public void PlayOneShot(AudioAsset asset)
        {
            if (asset.Category == AudioCategories.Music)
                throw new InvalidOperationException();

            AudioSource source = CreateSource(asset);
            source.Play();
            
            Object.Destroy(source.gameObject, GetDestroyDelay(source));
        }

        public void PlayOneShotAt(AudioAsset asset, Vector3 position, float maxDistance)
        {
            if (asset.Category == AudioCategories.Music)
                throw new InvalidOperationException();

            AudioSource source = CreateSource(asset);
            source.transform.position = position;
            PlayInScene(source, maxDistance);
        }

        public void PlayOneShotOn(AudioAsset asset, Transform emitter, float maxDistance)
        {
            if (asset.Category == AudioCategories.Music)
                throw new InvalidOperationException();

            AudioSource source = CreateSource(asset);
            source.transform.SetParent(emitter, false);
            PlayInScene(source, maxDistance);
        }

        public void PlayMusic(AudioAsset asset)
        {
            if (asset.Category != AudioCategories.Music)
                throw new InvalidOperationException();

            if (asset == _currentMusicAsset && _musicSource != null && _musicSource.isPlaying)
                return;
            
            StopMusic();
            
            _musicSource = CreateSource(asset);
            _musicSource.loop = true;

            // На паузе музыка продолжает играть, чтобы её громкость можно было настроить на слух.
            _musicSource.ignoreListenerPause = true;
            
            _currentMusicAsset = asset;
            
            _musicSource.Play();
        }

        public void Attach(AudioSource source, AudioAsset asset)
        {
            source.clip = asset.GetRandomClip();
            source.outputAudioMixerGroup = asset.OutputMixerGroup;
            source.pitch = asset.Pitch;
            source.volume = GetVolume(asset);

            _sources.RemoveAll(entry => entry.Source == null);
            _sources.Add((source, asset));
        }

        public void SetMuted(bool isMuted)
        {
            _isMuted = isMuted;
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            AudioListener.volume = _isMuted ? 0f : _volumes.GetGain(VolumeChannel.Master);

            foreach ((AudioSource source, AudioAsset asset) in _sources)
            {
                if (source != null)
                {
                    source.volume = GetVolume(asset);
                }
            }
        }

        private float GetVolume(AudioAsset asset)
        {
            VolumeChannel channel = asset.Category switch
            {
                AudioCategories.Music => VolumeChannel.Music,
                AudioCategories.Voice => VolumeChannel.Voice,
                _ => VolumeChannel.Effects,
            };

            return asset.Volume * _volumes.GetGain(channel);
        }

        private void StopMusic()
        {
            if (_musicSource == null)
                return;
            
            _musicSource.Stop();

            Object.Destroy(_musicSource.gameObject);

            _musicSource = null;
            _currentMusicAsset = null;
        }

        private void PlayInScene(AudioSource source, float maxDistance)
        {
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.maxDistance = maxDistance;
            source.Play();

            Object.Destroy(source.gameObject, GetDestroyDelay(source));
        }

        private AudioSource CreateSource(AudioAsset asset)
        {
            GameObject audioObject = new GameObject(asset.name);
            audioObject.transform.SetParent(_audioRoot.transform);
            
            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Attach(source, asset);
            audioObject.name = source.clip.name;

            return source;
        }

        private float GetDestroyDelay(AudioSource source)
        {
            return source.clip.length / source.pitch + DestroyDelayPadding;
        }
    }
}