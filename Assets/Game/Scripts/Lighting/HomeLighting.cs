using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Scripts.Lighting
{
    /// <summary>
    /// Переключает запечённый свет дома между этапами игры. Источники света нужны только для запекания
    /// и в игре всегда выключены.
    /// </summary>
    public class HomeLighting : MonoBehaviour
    {
        private const int ChannelCount = 3;
        private const int CoefficientCount = 9;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private LightingStage _startStage = LightingStage.Day;
        [SerializeField] private StageSetup[] _stages = new StageSetup[0];
        [SerializeField] private GameObject _festiveDecor;
        [SerializeField, Tooltip("Лампы, свечи, гирлянды и камин.")] private Renderer[] _glowingRenderers = new Renderer[0];

        public LightingStage StartStage => _startStage;
        public LightingStage CurrentStage { get; private set; }

        // В Awake пробы света сцены ещё не загружены.
        private void Start()
        {
            Apply(_startStage);
        }

        public void Apply(LightingStage stage)
        {
            LightingStageConfig config = GetSetup(stage).Config;

            ApplyEnvironment(stage);
            ApplyLightmaps(config.Lightmaps);
            ApplyProbes(config.ProbeCoefficients);
        }

        public void ApplyEnvironment(LightingStage stage)
        {
            LightingStageConfig config = GetSetup(stage).Config;

            CurrentStage = stage;
            RenderSettings.skybox = config.Skybox;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = config.AmbientColor;
            RenderSettings.reflectionIntensity = config.ReflectionIntensity;

            _festiveDecor.SetActive(config.HasFestiveDecor);
            SetGlow(config.IsGlowOn);
        }

        public StageSetup GetSetup(LightingStage stage)
        {
            foreach (StageSetup setup in _stages)
            {
                if (setup.Stage == stage)
                {
                    return setup;
                }
            }

            throw new InvalidOperationException($"Этап света {stage} не настроен в {name}.");
        }

        private static void ApplyLightmaps(Texture2D[] textures)
        {
            var lightmaps = new LightmapData[textures.Length];

            for (int i = 0; i < textures.Length; i++)
            {
                lightmaps[i] = new LightmapData { lightmapColor = textures[i] };
            }

            LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
            LightmapSettings.lightmaps = lightmaps;
        }

        private static void ApplyProbes(float[] coefficients)
        {
            LightProbes lightProbes = LightmapSettings.lightProbes;

            if (lightProbes == null || lightProbes.count * ChannelCount * CoefficientCount != coefficients.Length)
            {
                Debug.LogWarning("Пробы света не совпадают с запечёнными данными. Запеките свет дома заново.");
                return;
            }

            var probes = new SphericalHarmonicsL2[lightProbes.count];
            int index = 0;

            for (int i = 0; i < probes.Length; i++)
            {
                for (int channel = 0; channel < ChannelCount; channel++)
                {
                    for (int coefficient = 0; coefficient < CoefficientCount; coefficient++)
                    {
                        probes[i][channel, coefficient] = coefficients[index++];
                    }
                }
            }

            lightProbes.bakedProbes = probes;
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

        [Serializable]
        public class StageSetup
        {
            [SerializeField] private LightingStage _stage;
            [SerializeField] private LightingStageConfig _config;
            [SerializeField, Tooltip("Включается только на время запекания.")] private GameObject _bakeLights;

            public LightingStage Stage => _stage;
            public LightingStageConfig Config => _config;
            public GameObject BakeLights => _bakeLights;
        }
    }
}
