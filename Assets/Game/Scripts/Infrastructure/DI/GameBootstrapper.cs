using System;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    public class GameBootstrapper : IStartable
    {
        private readonly IGameStateMachine _stateMachine;

        public GameBootstrapper(IGameStateMachine stateMachine)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public void Start()
        {
            _stateMachine.Enter<BootstrapState>();
        }
    }
}
