using System;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Infrastructure.SaveLoad;
using Game.Scripts.RabbitPaw;

namespace Game.Scripts.Story
{
    // События, о которых игра вспоминает в следующих эпизодах.
    public class StoryProgress : IProgressWriter
    {
        /// <summary>В финале это место показывают пустым.</summary>
        public HidingPlace DaughterFoundAt { get; set; }

        /// <summary>Игрок услышал смешок в ответ на «Подыграть». Тогда в финале уловку можно повторить.</summary>
        public bool IsTrickAnswered { get; set; }

        /// <summary>Мама уже выиграла зайца. Дома начинается вечер, а не вступление, на улице сумерки.</summary>
        public bool IsRabbitWon { get; set; }

        /// <summary>Мама вынесла мусор и вернулась домой. Блины и мусор уже позади.</summary>
        public bool IsTrashTakenOut { get; set; }

        /// <summary>Мама попрощалась с дочкой и ушла за шоколадом.</summary>
        public bool IsLeftForChocolate { get; set; }

        /// <summary>Шоколад у мамы. На обратном пути она падает, а дома начинается финал.</summary>
        public bool IsChocolateBought { get; set; }

        /// <summary>Нитки, которыми пришита лапка зайца. По ним мама узнаёт его в финале.</summary>
        public ThreadColor PawThread { get; set; }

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
            IsTrashTakenOut = progress.IsTrashTakenOut;
            PawThread = progress.PawThread;
        }

        public void WriteProgress(PlayerProgress progress)
        {
            progress.DaughterFoundAt = DaughterFoundAt;
            progress.IsTrickAnswered = IsTrickAnswered;
            progress.IsRabbitWon = IsRabbitWon;
            progress.IsTrashTakenOut = IsTrashTakenOut;
            progress.PawThread = PawThread;
        }
    }
}
