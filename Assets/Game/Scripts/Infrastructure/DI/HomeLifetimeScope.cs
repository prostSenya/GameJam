using Game.Scripts.AppleCutting;
using Game.Scripts.Chocolate;
using Game.Scripts.Daughters;
using Game.Scripts.Doors;
using Game.Scripts.Evening;
using Game.Scripts.Finale;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Pancakes;
using Game.Scripts.RabbitPaw;
using Game.Scripts.Story;
using Game.Scripts.Tutorial;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class HomeLifetimeScope : SceneLifetimeScope
    {
        [SerializeField] private Daughter _daughter;
        [SerializeField] private TutorialStage _tutorialStage;
        [SerializeField] private HideAndSeekStage _hideAndSeekStage;
        [SerializeField] private AppleStage _appleStage;
        [SerializeField] private PancakeStage _pancakeStage;
        [SerializeField] private EveningStage _eveningStage;
        [SerializeField] private RabbitPawStage _rabbitPawStage;
        [SerializeField] private FarewellStage _farewellStage;
        [SerializeField] private FinaleStage _finaleStage;
        [SerializeField, Tooltip("Входная дверь. Через неё мама с дочкой выходят на улицу.")] private Door _entranceDoor;

        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем начинается история.
            base.Configure(builder);

            builder.RegisterComponent(_daughter);
            builder.RegisterComponent(_tutorialStage);
            builder.RegisterComponent(_hideAndSeekStage);
            builder.RegisterComponent(_appleStage);
            builder.RegisterComponent(_pancakeStage);
            builder.RegisterComponent(_eveningStage);
            builder.RegisterComponent(_rabbitPawStage);
            builder.RegisterComponent(_farewellStage);
            builder.RegisterComponent(_finaleStage);
            builder.Register<TutorialEpisode>(Lifetime.Singleton);
            builder.Register<HideAndSeekEpisode>(Lifetime.Singleton);
            builder.Register<AppleEpisode>(Lifetime.Singleton);
            builder.Register<PancakeFrying>(Lifetime.Singleton);
            builder.Register<PancakeEpisode>(Lifetime.Singleton);
            builder.Register<EveningEpisode>(Lifetime.Singleton);
            builder.Register<RabbitPawEpisode>(Lifetime.Singleton);
            builder.Register<FarewellEpisode>(Lifetime.Singleton);
            builder.Register<EmptySpotEpisode>(Lifetime.Singleton);
            builder.Register<FinaleEpisode>(Lifetime.Singleton);
            builder.Register<CreditsEpisode>(Lifetime.Singleton);
            builder.Register<StreetExitEpisode>(Lifetime.Singleton).WithParameter(_entranceDoor);
            builder.RegisterEntryPoint<HomeStory>();
        }
    }
}
