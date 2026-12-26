using Game.Scripts.AppleCutting;
using Game.Scripts.Daughters;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Story;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class HomeLifetimeScope : SceneLifetimeScope
    {
        [SerializeField] private Daughter _daughter;
        [SerializeField] private HideAndSeekStage _hideAndSeekStage;
        [SerializeField] private AppleStage _appleStage;

        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем начинается история.
            base.Configure(builder);

            builder.RegisterComponent(_daughter);
            builder.RegisterComponent(_hideAndSeekStage);
            builder.RegisterComponent(_appleStage);
            builder.Register<HideAndSeekEpisode>(Lifetime.Singleton);
            builder.Register<AppleEpisode>(Lifetime.Singleton);
            builder.RegisterEntryPoint<HomeStory>();
        }
    }
}
