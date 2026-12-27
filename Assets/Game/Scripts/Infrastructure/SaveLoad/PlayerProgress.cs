using System;
using Game.Scripts.HideAndSeek;

namespace Game.Scripts.Infrastructure.SaveLoad
{
    [Serializable]
    public class PlayerProgress
    {
        public HidingPlace DaughterFoundAt;
        public bool IsTrickAnswered;
        public bool IsRabbitWon;
    }
}
