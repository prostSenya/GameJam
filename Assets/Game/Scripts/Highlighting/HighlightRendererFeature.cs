using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.Highlighting
{
    // Подключён в PC_Renderer и Mobile_Renderer. Вид контура настраивается в материале.
    public class HighlightRendererFeature : ScriptableRendererFeature
    {
        [SerializeField, Tooltip("Материал с шейдером Game/Highlight.")] private Material _material;

        private HighlightPass _pass;

        public override void Create()
        {
            _pass = new HighlightPass();
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            CameraType cameraType = renderingData.cameraData.cameraType;

            // Камера предмета в руках рисует поверх готового кадра, подсвеченных предметов она не видит.
            if (renderingData.cameraData.renderType == CameraRenderType.Overlay)
            {
                return;
            }

            if (_material == null || !Highlight.IsAnyActive
                || cameraType != CameraType.Game && cameraType != CameraType.SceneView)
            {
                return;
            }

            _pass.Setup(_material);
            renderer.EnqueuePass(_pass);
        }
    }
}
