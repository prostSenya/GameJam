namespace Game.Scripts.Highlighting
{
    // Слои рендера, по которым HighlightRendererFeature находит подсвеченные предметы. На физику и свет не влияют.
    public static class HighlightLayers
    {
        public const uint Strong = 1u << 29;
        public const uint Nearby = 1u << 30;
        public const uint Aimed = 1u << 31;
        public const uint All = Strong | Nearby | Aimed;
    }
}
