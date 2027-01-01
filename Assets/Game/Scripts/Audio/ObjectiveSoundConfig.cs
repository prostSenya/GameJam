using UnityEngine;

namespace Game.Scripts.Audio
{
    [CreateAssetMenu(fileName = "ObjectiveSoundConfig", menuName = "Game/Static Data/Objective Sound Config", order = 7)]
    public class ObjectiveSoundConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Глава закончена. Пока не указан, сигнала нет.")] private AudioAsset _chapterCompleted;

        public AudioAsset ChapterCompleted => _chapterCompleted;
    }
}
