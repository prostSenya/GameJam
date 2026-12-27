using System;
using Game.Scripts.Infrastructure.StaticData;

namespace Game.Scripts.Audio
{
    public class ObjectiveSounds : IObjectiveSounds
    {
        private readonly IAudioService _audioService;
        private readonly IStaticDataService _staticData;

        public ObjectiveSounds(IAudioService audioService, IStaticDataService staticData)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
        }

        public void PlayChapterCompleted()
        {
            AudioAsset asset = _staticData.ObjectiveSounds.ChapterCompleted;

            if (asset != null && asset.HasClips)
            {
                _audioService.PlayOneShot(asset);
            }
        }
    }
}
