using Game.Scripts.Daughters;
using Game.Scripts.Stairs;
using Game.Scripts.Story;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class StreetLifetimeScope : SceneLifetimeScope
    {
        [SerializeField, Tooltip("Середина спуска с крыльца. Здесь дочка поскальзывается.")] private PlayerZone _middleOfStairs;

        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем дочка встаёт рядом с ней.
            base.Configure(builder);

            builder.RegisterComponent(_middleOfStairs);
            builder.Register<DaughterFactory>(Lifetime.Singleton);
            builder.Register<StairsEpisode>(Lifetime.Singleton);
            builder.RegisterEntryPoint<StreetStory>();
        }
    }
}
