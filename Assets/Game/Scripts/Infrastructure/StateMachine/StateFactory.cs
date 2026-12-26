using System;
using VContainer;

namespace Game.Scripts.Infrastructure.StateMachine
{
    // Состояния зависят от машины, а машина от состояний. Фабрика разрывает этот цикл: состояние создаётся при входе.
    public class StateFactory : IStateFactory
    {
        private readonly IObjectResolver _resolver;

        public StateFactory(IObjectResolver resolver)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public TState Create<TState>() where TState : class, IExitableState
        {
            return _resolver.Resolve<TState>();
        }
    }
}
