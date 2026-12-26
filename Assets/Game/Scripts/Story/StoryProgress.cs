using System;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Infrastructure.SaveLoad;

namespace Game.Scripts.Story
{
    // События, о которых игра вспоминает в следующих эпизодах.
    public class StoryProgress : IProgressWriter
    {
        /// <summary>В финале это место показывают пустым.</summary>
        public HidingPlace DaughterFoundAt { get; set; }

        public StoryProgress(ISaveLoadService saveLoadService)
        {
            if (saveLoadService == null)
            {
                throw new ArgumentNullException(nameof(saveLoadService));
            }

            saveLoadService.Register(this);
        }

        public void ReadProgress(PlayerProgress progress)
        {
            DaughterFoundAt = progress.DaughterFoundAt;
        }

        public void WriteProgress(PlayerProgress progress)
        {
            progress.DaughterFoundAt = DaughterFoundAt;
        }
    }
}
