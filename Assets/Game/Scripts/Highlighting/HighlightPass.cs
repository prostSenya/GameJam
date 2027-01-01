using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.Highlighting
{
    // Рисует силуэты подсвеченных предметов в маску, затем обводит их поверх изображения.
    public class HighlightPass : ScriptableRenderPass
    {
        private const int MaskNearbyPass = 0;
        private const int MaskAimedPass = 1;
        private const int MaskStrongPass = 2;
        private const int CompositePass = 3;

        private static readonly List<ShaderTagId> ShaderTags = new()
        {
            new ShaderTagId("UniversalForward"),
            new ShaderTagId("UniversalForwardOnly"),
            new ShaderTagId("SRPDefaultUnlit"),
        };

        private Material _material;

        public HighlightPass()
        {
            renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
            requiresIntermediateTexture = true;
        }

        public void Setup(Material material)
        {
            _material = material;
        }

        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            var resourceData = frameData.Get<UniversalResourceData>();
            var cameraData = frameData.Get<UniversalCameraData>();

            TextureHandle mask = CreateMask(renderGraph, cameraData);

            RecordMask(renderGraph, frameData, resourceData, mask);
            RecordComposite(renderGraph, resourceData, mask);
        }

        private static TextureHandle CreateMask(RenderGraph renderGraph, UniversalCameraData cameraData)
        {
            // Число выборок MSAA должно совпадать с буфером глубины камеры.
            RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
            descriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
            descriptor.depthStencilFormat = GraphicsFormat.None;

            return UniversalRenderer.CreateRenderGraphTexture(renderGraph, descriptor, "_HighlightMask", true,
                FilterMode.Bilinear);
        }

        private void RecordMask(RenderGraph renderGraph, ContextContainer frameData, UniversalResourceData resourceData,
            TextureHandle mask)
        {
            using IRasterRenderGraphBuilder builder =
                renderGraph.AddRasterRenderPass("Highlight Mask", out MaskPassData passData);

            passData.Nearby = CreateRendererList(renderGraph, frameData, HighlightLayers.Nearby, MaskNearbyPass);
            passData.Aimed = CreateRendererList(renderGraph, frameData, HighlightLayers.Aimed, MaskAimedPass);
            passData.Strong = CreateRendererList(renderGraph, frameData, HighlightLayers.Strong, MaskStrongPass);

            builder.UseRendererList(passData.Nearby);
            builder.UseRendererList(passData.Aimed);
            builder.UseRendererList(passData.Strong);
            builder.SetRenderAttachment(mask, 0);
            builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Read);
            builder.SetRenderFunc(static (MaskPassData data, RasterGraphContext context) =>
            {
                context.cmd.DrawRendererList(data.Nearby);
                context.cmd.DrawRendererList(data.Aimed);
                context.cmd.DrawRendererList(data.Strong);
            });
        }

        private void RecordComposite(RenderGraph renderGraph, UniversalResourceData resourceData, TextureHandle mask)
        {
            using IRasterRenderGraphBuilder builder =
                renderGraph.AddRasterRenderPass("Highlight Composite", out CompositePassData passData);

            passData.Mask = mask;
            passData.Material = _material;

            builder.UseTexture(mask);
            builder.SetRenderAttachment(resourceData.activeColorTexture, 0);
            builder.SetRenderFunc(static (CompositePassData data, RasterGraphContext context) =>
                Blitter.BlitTexture(context.cmd, data.Mask, new Vector4(1f, 1f, 0f, 0f), data.Material, CompositePass));
        }

        private RendererListHandle CreateRendererList(RenderGraph renderGraph, ContextContainer frameData, uint layer,
            int passIndex)
        {
            var renderingData = frameData.Get<UniversalRenderingData>();
            var cameraData = frameData.Get<UniversalCameraData>();
            var lightData = frameData.Get<UniversalLightData>();

            DrawingSettings drawing = RenderingUtils.CreateDrawingSettings(ShaderTags, renderingData, cameraData, lightData,
                SortingCriteria.CommonOpaque);
            drawing.overrideMaterial = _material;
            drawing.overrideMaterialPassIndex = passIndex;

            var filtering = new FilteringSettings(RenderQueueRange.all, -1, layer);

            return renderGraph.CreateRendererList(new RendererListParams(renderingData.cullResults, drawing, filtering));
        }

        private class MaskPassData
        {
            public RendererListHandle Nearby;
            public RendererListHandle Aimed;
            public RendererListHandle Strong;
        }

        private class CompositePassData
        {
            public TextureHandle Mask;
            public Material Material;
        }
    }
}
