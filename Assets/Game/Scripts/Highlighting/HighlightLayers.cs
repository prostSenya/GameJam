namespace Game.Scripts.Highlighting
{
    // Слои рендера, по которым HighlightRendererFeature находит подсвеченные предметы. На физику и свет не влияют.
    public static class HighlightLayers
    {
        public const uint Nearby = 1u << 30;
        public const uint Aimed = 1u << 31;
    }
}
