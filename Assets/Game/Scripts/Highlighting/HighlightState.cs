namespace Game.Scripts.Highlighting
{
    public enum HighlightState
    {
        None,
        Nearby,
        Aimed,

        /// <summary>Как Aimed, но с более яркой заливкой.</summary>
        Strong,
    }
}
