using System;
using UnityEngine;

namespace Game.Scripts.Audio
{
    // Настройки громкости. Хранятся отдельно от прогресса, чтобы не сбрасываться вместе с ним.
    public class AudioVolumes : IAudioVolumes
    {
        private const string KeyPrefix = "Volume.";
        private const float DefaultValue = 1f;

        private readonly float[] _values;

        public event Action Changed;

        public AudioVolumes()
        {
            _values = new float[Enum.GetValues(typeof(VolumeChannel)).Length];

            for (int i = 0; i < _values.Length; i++)
            {
                _values[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(GetKey((VolumeChannel)i), DefaultValue));
            }
        }

        public float Get(VolumeChannel channel)
        {
            return _values[(int)channel];
        }

        public float GetGain(VolumeChannel channel)
        {
            // На слух громкость меняется неравномерно. Квадрат делает ход ползунка ровнее.
            float value = Get(channel);

            return value * value;
        }

        public void Set(VolumeChannel channel, float value)
        {
            _values[(int)channel] = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(GetKey(channel), Get(channel));
            Changed?.Invoke();
        }

        public void Save()
        {
            PlayerPrefs.Save();
        }

        private static string GetKey(VolumeChannel channel)
        {
            return KeyPrefix + channel;
        }
    }
}
