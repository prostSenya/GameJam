using Game.Scripts.Chocolate;
using Game.Scripts.ClawGame;
using Game.Scripts.Daughters;
using Game.Scripts.Doors;
using Game.Scripts.Evening;
using Game.Scripts.Shop;
using Game.Scripts.Story;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class ShopLifetimeScope : SceneLifetimeScope
    {
        [SerializeField] private ShopCounter _counter;
        [SerializeField] private ClawMachine _clawMachine;
        [SerializeField] private ChocolateShopStage _chocolateStage;
        [SerializeField, Tooltip("Через неё мама вечером выходит на улицу. Днём заперта.")] private Door _entranceDoor;

        protected override void Configure(IContainerBuilder builder)
        {
            // Мама создаётся раньше, чем дочка встаёт рядом с ней.
            base.Configure(builder);

            builder.RegisterComponent(_counter);
            builder.RegisterComponent(_clawMachine);
            builder.RegisterComponent(_chocolateStage);
            builder.Register<DaughterFactory>(Lifetime.Singleton);
            builder.Register<OrderEpisode>(Lifetime.Singleton);
            builder.Register<ClawGameEpisode>(Lifetime.Singleton);
            builder.Register<ReturnHomeEpisode>(Lifetime.Singleton);
            builder.Register<ChocolateShopEpisode>(Lifetime.Singleton);
            builder.Register<StreetExitEpisode>(Lifetime.Singleton).WithParameter(_entranceDoor);
            builder.RegisterEntryPoint<ShopStory>();
        }
    }
}
