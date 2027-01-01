namespace Game.Scripts.Infrastructure.StateMachine
{
    public interface IStateFactory
    {
        TState Create<TState>() where TState : class, IExitableState;
    }
}
