using UnityEngine;

namespace Game.Scripts.Lighting
{
    public class HomeLighting : StageLighting
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private GameObject _festiveDecor;
        [SerializeField, Tooltip("Лампы, свечи, гирлянды и камин.")] private Renderer[] _glowingRenderers = new Renderer[0];

        protected override void ApplyScene(LightingStageConfig config)
        {
            _festiveDecor.SetActive(config.HasFestiveDecor);
            SetGlow(config.IsGlowOn);
        }

        private void SetGlow(bool isOn)
        {
            MaterialPropertyBlock block = null;

            if (!isOn)
            {
                block = new MaterialPropertyBlock();
                block.SetColor(EmissionColorId, Color.black);
            }

            foreach (Renderer glowingRenderer in _glowingRenderers)
            {
                // Лампу могли удалить из сцены.
                if (glowingRenderer != null)
                {
                    glowingRenderer.SetPropertyBlock(block);
                }
            }
        }
    }
}
