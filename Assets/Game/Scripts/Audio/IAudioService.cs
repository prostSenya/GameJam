using UnityEngine;

namespace Game.Scripts.Audio
{
    public interface IAudioService
    {
        void PlayOneShot(AudioAsset asset);
        void PlayOneShotAt(AudioAsset asset, Vector3 position, float maxDistance);
        void PlayMusic(AudioAsset asset);
    }
}