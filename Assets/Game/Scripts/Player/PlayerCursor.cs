namespace Game.Scripts.Player
{
    public enum PlayerCursor
    {
        /// <summary>Мышь управляет обзором.</summary>
        Locked,

        /// <summary>Вместо курсора за мышью следует точка прицела. Для выбора мышью.</summary>
        Dot,

        /// <summary>Обычный системный курсор, когда мамой никто не управляет.</summary>
        System,

        /// <summary>Положение мыши меняется, но курсора не видно.</summary>
        HiddenPointer,
    }
}
