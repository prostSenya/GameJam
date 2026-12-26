namespace Game.Scripts.Infrastructure.StateMachine
{
    public interface IState : IExitableState
    {
        void Enter();
    }
}
