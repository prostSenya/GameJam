namespace Game.Scripts.Daughters
{
    // Значения совпадают с параметром Pose в Daughter.controller.
    public enum DaughterPose
    {
        Standing = 0,
        Sitting = 1,
        Fallen = 2,

        /// <summary>Коленями на стуле, руки на столе.</summary>
        Kneeling = 3,

        /// <summary>На стуле, левой рукой держит зайца за лапку.</summary>
        HoldingPaw = 4,

        /// <summary>На стуле, правой рукой показывает на одну из трёх катушек. Стороны — со стороны мамы.</summary>
        PointingLeft = 5,
        PointingMiddle = 6,
        PointingRight = 7,

        /// <summary>На стуле, правая рука со шрамом лежит рядом с лапкой зайца.</summary>
        ShowingScar = 8,
    }
}
