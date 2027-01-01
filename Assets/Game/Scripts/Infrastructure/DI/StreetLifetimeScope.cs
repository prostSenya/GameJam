using Game.Scripts.Chocolate;
using Game.Scripts.Daughters;
using Game.Scripts.Evening;
using Game.Scripts.Shop;
using Game.Scripts.Stairs;
using Game.Scripts.Story;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class StreetLifetimeScope : SceneLifetimeScope
    {
        [SerializeField, Tooltip("Середина спуска с крыльца. Днём здесь поскальзывается дочка, в сумерках мама.")] private PlayerZone _middleOfStairs;
        [SerializeField] private Entrance _shopEntrance;
        [SerializeField] private TrashStage _trashStage;
        [SerializeField] private ChocolateRoadStage _chocolateRoadStage;

        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем дочка встаёт рядом с ней.
            base.Configure(builder);

            builder.RegisterComponent(_middleOfStairs);
            builder.RegisterComponent(_trashStage);
            builder.RegisterComponent(_chocolateRoadStage);
            builder.Register<DaughterFactory>(Lifetime.Singleton);
            builder.Register<StairsEpisode>(Lifetime.Singleton);
            builder.Register<ShopEntranceEpisode>(Lifetime.Singleton).WithParameter(_shopEntrance);
            builder.Register<SlipEpisode>(Lifetime.Singleton);
            builder.Register<TrashEpisode>(Lifetime.Singleton);
            builder.Register<FallEpisode>(Lifetime.Singleton);
            builder.Register<ChocolateRoadEpisode>(Lifetime.Singleton);
            builder.RegisterEntryPoint<StreetStory>();
        }
    }
}
