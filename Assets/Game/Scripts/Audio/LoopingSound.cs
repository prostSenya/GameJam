using UnityEngine;

namespace Game.Scripts.Audio
{
    // Постоянный звук предмета, например мультфильм из телевизора.
    [RequireComponent(typeof(AudioSource))]
    public class LoopingSound : MonoBehaviour
    {
        [SerializeField, Tooltip("Пока не указан, предмет молчит.")] private AudioAsset _asset;
        [SerializeField] private AudioSource _source;

        private void Start()
        {
            if (_asset == null)
            {
                return;
            }

            _source.clip = _asset.GetRandomClip();
            _source.outputAudioMixerGroup = _asset.OutputMixerGroup;
            _source.volume = _asset.Volume;
            _source.pitch = _asset.Pitch;
            _source.loop = true;
            _source.Play();
        }
    }
}
