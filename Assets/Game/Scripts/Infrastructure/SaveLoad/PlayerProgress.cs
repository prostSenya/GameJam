using System;
using Game.Scripts.HideAndSeek;
using Game.Scripts.RabbitPaw;

namespace Game.Scripts.Infrastructure.SaveLoad
{
    [Serializable]
    public class PlayerProgress
    {
        public HidingPlace DaughterFoundAt;
        public bool IsTrickAnswered;
        public bool IsRabbitWon;
        public bool IsTrashTakenOut;
        public bool IsLeftForChocolate;
        public bool IsChocolateBought;
        public ThreadColor PawThread;
    }
}
