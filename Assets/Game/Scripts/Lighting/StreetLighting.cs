using UnityEngine;

namespace Game.Scripts.Lighting
{
    public class StreetLighting : StageLighting
    {
        [SerializeField, Tooltip("Светящиеся окна и стёкла фонарей поверх зданий. Днём выключены.")] private GameObject _glow;

        protected override void ApplyScene(LightingStageConfig config)
        {
            RenderSettings.fogColor = config.FogColor;
            _glow.SetActive(config.IsGlowOn);
        }
    }
}
