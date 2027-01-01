using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Game.Scripts.Lighting.Editor
{
    public static class LightingBaker
    {
        private const string MenuRoot = "Game/Свет сцены/";

        private static readonly Queue<LightingStage> Queue = new Queue<LightingStage>();

        private static Vector4[] _layout;

        public static bool IsBaking => Queue.Count > 0;

        [MenuItem(MenuRoot + "Запечь все этапы")]
        public static void BakeAll()
        {
            Bake(FindLighting().Stages.Select(setup => setup.Stage).ToArray(), null);
        }

        // Остальные этапы остаются прежними, поэтому раскладка карт не должна измениться.
        [MenuItem(MenuRoot + "Запечь только день")]
        public static void BakeDay()
        {
            Bake(new[] { LightingStage.Day }, ReadLayout());
        }

        // День запекается последним: его карты и отражения остаются у сцены.
        [MenuItem(MenuRoot + "Запечь сумерки и день")]
        public static void BakeDuskAndDay()
        {
            Bake(new[] { LightingStage.Dusk, LightingStage.Day }, ReadLayout());
        }

        [MenuItem(MenuRoot + "Показать день")]
        public static void ShowDay()
        {
            FindLighting().Apply(LightingStage.Day);
        }

        [MenuItem(MenuRoot + "Показать сумерки")]
        public static void ShowDusk()
        {
            FindLighting().Apply(LightingStage.Dusk);
        }

        [MenuItem(MenuRoot + "Показать финал")]
        public static void ShowFinale()
        {
            FindLighting().Apply(LightingStage.Finale);
        }

        private static void Bake(LightingStage[] stages, Vector4[] layout)
        {
            if (IsBaking || Lightmapping.isRunning)
            {
                Debug.LogWarning("Свет уже запекается.");
                return;
            }

            _layout = layout;

            foreach (LightingStage stage in stages)
            {
                Queue.Enqueue(stage);
            }

            Lightmapping.bakeCompleted += OnBakeCompleted;
            Lightmapping.bakeCancelled += OnBakeCancelled;
            StartBake();
        }

        // delayCall не срабатывает, пока окно Unity в фоне, поэтому следующий этап ждёт обычного обновления.
        private static void StartNextBake()
        {
            if (Lightmapping.isRunning)
            {
                return;
            }

            EditorApplication.update -= StartNextBake;
            StartBake();
        }

        private static void StartBake()
        {
            StageLighting lighting = FindLighting();
            LightingStage stage = Queue.Peek();

            lighting.ApplyEnvironment(stage);
            lighting.GetSetup(stage).BakeLights.SetActive(true);

            if (!Lightmapping.BakeAsync())
            {
                Debug.LogError($"Не удалось начать запекание этапа {stage}.");
                Finish();
            }
        }

        private static void OnBakeCompleted()
        {
            LightingStage stage = Queue.Peek();
            StageLighting lighting = FindLighting();
            StageLighting.StageSetup setup = lighting.GetSetup(stage);

            setup.BakeLights.SetActive(false);

            if (!IsLayoutSame())
            {
                Debug.LogError("Раскладка карт освещения отличается между этапами. Запекание остановлено.");
                Finish();
                return;
            }

            setup.Config.SetBakedData(CopyLightmaps(setup), ReadProbes());
            AssetDatabase.SaveAssetIfDirty(setup.Config);
            Debug.Log($"Свет этапа {stage} запечён.");
            Queue.Dequeue();

            if (Queue.Count > 0)
            {
                EditorApplication.update += StartNextBake;
                return;
            }

            Finish();
        }

        private static void OnBakeCancelled()
        {
            Debug.LogWarning("Запекание света отменено.");
            Finish();
        }

        private static void Finish()
        {
            Queue.Clear();
            EditorApplication.update -= StartNextBake;
            Lightmapping.bakeCompleted -= OnBakeCompleted;
            Lightmapping.bakeCancelled -= OnBakeCancelled;

            StageLighting lighting = FindLighting();

            foreach (StageLighting.StageSetup setup in lighting.Stages)
            {
                setup.BakeLights.SetActive(false);
            }

            lighting.Apply(lighting.StartStage);
            EditorSceneManager.MarkSceneDirty(lighting.gameObject.scene);
        }

        // Карты можно подменять, только если каждый предмет занимает на них одно и то же место.
        private static bool IsLayoutSame()
        {
            Vector4[] layout = ReadLayout();

            if (_layout == null)
            {
                _layout = layout;
                return true;
            }

            if (_layout.Length != layout.Length)
            {
                return false;
            }

            for (int i = 0; i < _layout.Length; i++)
            {
                if ((_layout[i] - layout[i]).sqrMagnitude > 1e-8f)
                {
                    return false;
                }
            }

            return true;
        }

        private static Vector4[] ReadLayout()
        {
            var layout = new List<Vector4>();

            foreach (MeshRenderer renderer in FindLighting().gameObject.scene.GetRootGameObjects().GetRenderers())
            {
                if (renderer.lightmapIndex >= 0 && renderer.lightmapIndex < LightmapSettings.lightmaps.Length)
                {
                    layout.Add(renderer.lightmapScaleOffset + Vector4.one * (renderer.lightmapIndex * 10f));
                }
            }

            return layout.ToArray();
        }

        private static IEnumerable<MeshRenderer> GetRenderers(this GameObject[] roots)
        {
            foreach (GameObject root in roots)
            {
                foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    yield return renderer;
                }
            }
        }

        private static Texture2D[] CopyLightmaps(StageLighting.StageSetup setup)
        {
            LightingStage stage = setup.Stage;
            string configPath = AssetDatabase.GetAssetPath(setup.Config);
            string folder = $"{configPath.Substring(0, configPath.LastIndexOf('/'))}/{stage}";
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();

            LightmapData[] source = LightmapSettings.lightmaps;
            var copies = new Texture2D[source.Length];

            for (int i = 0; i < source.Length; i++)
            {
                string sourcePath = AssetDatabase.GetAssetPath(source[i].lightmapColor);
                string targetPath = $"{folder}/Lightmap_{stage}_{i}{Path.GetExtension(sourcePath)}";

                AssetDatabase.DeleteAsset(targetPath);
                AssetDatabase.CopyAsset(sourcePath, targetPath);
                copies[i] = AssetDatabase.LoadAssetAtPath<Texture2D>(targetPath);
            }

            return copies;
        }

        private static float[] ReadProbes()
        {
            LightProbes lightProbes = LightmapSettings.lightProbes;

            if (lightProbes == null)
            {
                return new float[0];
            }

            var coefficients = new List<float>();

            foreach (SphericalHarmonicsL2 probe in lightProbes.bakedProbes)
            {
                for (int channel = 0; channel < 3; channel++)
                {
                    for (int coefficient = 0; coefficient < 9; coefficient++)
                    {
                        coefficients.Add(probe[channel, coefficient]);
                    }
                }
            }

            return coefficients.ToArray();
        }

        private static StageLighting FindLighting()
        {
            StageLighting lighting = UnityEngine.Object.FindFirstObjectByType<StageLighting>();

            if (lighting == null)
            {
                throw new InvalidOperationException($"В сцене {SceneManager.GetActiveScene().name} нет StageLighting.");
            }

            return lighting;
        }
    }
}
