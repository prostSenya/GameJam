using Game.Scripts.Daughters;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class StreetLifetimeScope : SceneLifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем дочка встаёт рядом с ней.
            base.Configure(builder);

            builder.RegisterEntryPoint<DaughterCompanion>();
        }
    }
}
