using Game.Scripts.Lighting;
using Game.Scripts.Story;
using UnityEngine;

namespace Game.Scripts.Chocolate
{
    // Улица, по которой мама вечером идёт за шоколадом и обратно.
    public class ChocolateRoadStage : MonoBehaviour
    {
        [SerializeField] private StreetLighting _lighting;
        [SerializeField] private ParticleSystem _snowfall;
        [SerializeField] private Entrance _shopEntrance;
        [SerializeField] private Entrance _homeEntrance;
        [SerializeField, Tooltip("Здесь мама стоит, когда вышла из магазина.")] private Transform _shopExitPoint;
        [SerializeField, Tooltip("Плитка, которую мама несёт домой. До этого выключена.")] private Transform _chocolate;

        public Entrance ShopEntrance => _shopEntrance;
        public Entrance HomeEntrance => _homeEntrance;
        public Transform ShopExitPoint => _shopExitPoint;
        public Transform Chocolate => _chocolate;

        public void ShowEvening(ChocolateConfig config)
        {
            ParticleSystem.MainModule main = _snowfall.main;
            ParticleSystem.EmissionModule emission = _snowfall.emission;

            _lighting.Apply(LightingStage.Dusk);
            RenderSettings.fogStartDistance = config.FogStartDistance;
            RenderSettings.fogEndDistance = config.FogEndDistance;
            main.maxParticles = Mathf.RoundToInt(main.maxParticles * config.SnowMultiplier);
            emission.rateOverTimeMultiplier *= config.SnowMultiplier;
        }
    }
}
