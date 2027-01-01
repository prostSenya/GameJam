using System;

namespace Game.Scripts.Audio
{
    public interface IAudioVolumes
    {
        event Action Changed;

        /// <summary>Положение ползунка от 0 до 1.</summary>
        float Get(VolumeChannel channel);

        /// <summary>Множитель громкости для источника звука.</summary>
        float GetGain(VolumeChannel channel);
        void Set(VolumeChannel channel, float value);
        void Save();
    }
}
