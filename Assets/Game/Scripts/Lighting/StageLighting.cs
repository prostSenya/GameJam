using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Scripts.Lighting
{
    /// <summary>
    /// Переключает запечённый свет сцены между этапами игры. Источники света нужны только для запекания
    /// и в игре всегда выключены.
    /// </summary>
    public abstract class StageLighting : MonoBehaviour
    {
        private const int ChannelCount = 3;
        private const int CoefficientCount = 9;

        [SerializeField] private LightingStage _startStage = LightingStage.Day;
        [SerializeField] private StageSetup[] _stages = new StageSetup[0];

        public LightingStage StartStage => _startStage;
        public IReadOnlyList<StageSetup> Stages => _stages;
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

            ApplyScene(config);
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

        /// <summary>То, что меняется вместе со светом только в этой сцене.</summary>
        protected abstract void ApplyScene(LightingStageConfig config);

        private static void ApplyLightmaps(IReadOnlyList<Texture2D> textures)
        {
            var lightmaps = new LightmapData[textures.Count];

            for (int i = 0; i < textures.Count; i++)
            {
                lightmaps[i] = new LightmapData { lightmapColor = textures[i] };
            }

            LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
            LightmapSettings.lightmaps = lightmaps;
        }

        private void ApplyProbes(float[] coefficients)
        {
            LightProbes lightProbes = LightmapSettings.lightProbes;

            if (lightProbes == null || lightProbes.count * ChannelCount * CoefficientCount != coefficients.Length)
            {
                Debug.LogWarning($"Пробы света не совпадают с запечёнными данными. Запеките свет сцены {gameObject.scene.name} заново.");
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
