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

        /// <summary>Игрок услышал смешок в ответ на «Подыграть». Тогда в финале уловку можно повторить.</summary>
        public bool IsTrickAnswered { get; set; }

        /// <summary>Мама уже выиграла зайца. Дома начинается вечер, а не вступление.</summary>
        public bool IsRabbitWon { get; set; }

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
            IsTrickAnswered = progress.IsTrickAnswered;
            IsRabbitWon = progress.IsRabbitWon;
        }

        public void WriteProgress(PlayerProgress progress)
        {
            progress.DaughterFoundAt = DaughterFoundAt;
            progress.IsTrickAnswered = IsTrickAnswered;
            progress.IsRabbitWon = IsRabbitWon;
        }
    }
}
