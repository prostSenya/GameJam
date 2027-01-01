using UnityEngine;

namespace Game.Scripts.Audio
{
    public interface IAudioService
    {
        void PlayOneShot(AudioAsset asset);
        void PlayOneShotAt(AudioAsset asset, Vector3 position, float maxDistance);

        /// <summary>Звук движется вместе с emitter.</summary>
        void PlayOneShotOn(AudioAsset asset, Transform emitter, float maxDistance);

        void PlayMusic(AudioAsset asset);

        /// <summary>Настраивает источник, который стоит в сцене, и дальше меняет его громкость вместе с настройками.</summary>
        void Attach(AudioSource source, AudioAsset asset);

        /// <summary>Обрывает все звуки разом, даже музыку и ветер. Настройки громкости не меняются.</summary>
        void SetMuted(bool isMuted);
    }
}