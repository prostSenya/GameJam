using UnityEngine;

namespace Game.Scripts.Lighting
{
    [CreateAssetMenu(fileName = "LightingStageConfig", menuName = "Game/Lighting/Stage Config", order = 0)]
    public class LightingStageConfig : ScriptableObject
    {
        [Header("Окружение")]
        [SerializeField] private Material _skybox;
        [SerializeField, ColorUsage(false, true)] private Color _ambientColor = Color.gray;
        [SerializeField, Range(0f, 1f)] private float _reflectionIntensity = 1f;

        [SerializeField, Tooltip("Используется только на улице: дома тумана нет.")] private Color _fogColor = Color.gray;

        [Header("Предметы")]
        [SerializeField] private bool _hasFestiveDecor = true;
        [SerializeField, Tooltip("Светятся ли лампочки, свечи и камин.")] private bool _isGlowOn = true;

        [Header("Запечённые данные, заполняются командой запекания")]
        [SerializeField] private Texture2D[] _lightmaps = new Texture2D[0];
        [SerializeField, HideInInspector] private float[] _probeCoefficients = new float[0];

        public Material Skybox => _skybox;
        public Color AmbientColor => _ambientColor;
        public float ReflectionIntensity => _reflectionIntensity;
        public Color FogColor => _fogColor;
        public bool HasFestiveDecor => _hasFestiveDecor;
        public bool IsGlowOn => _isGlowOn;
        public Texture2D[] Lightmaps => _lightmaps;
        public float[] ProbeCoefficients => _probeCoefficients;

#if UNITY_EDITOR
        public void SetBakedData(Texture2D[] lightmaps, float[] probeCoefficients)
        {
            _lightmaps = lightmaps;
            _probeCoefficients = probeCoefficients;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
