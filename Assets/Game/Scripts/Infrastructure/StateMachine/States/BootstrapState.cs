using System;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StaticData;

namespace Game.Scripts.Infrastructure.StateMachine.States
{
    public class BootstrapState : IState
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly IStaticDataService _staticData;

        public BootstrapState(IGameStateMachine stateMachine, ISceneLoader sceneLoader, IStaticDataService staticData)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
        }

        public void Enter()
        {
            _staticData.Load();

            if (_sceneLoader.ActiveSceneName == SceneNames.Bootstrap)
            {
                _stateMachine.Enter<LoadSceneState, string>(_staticData.StartScene.SceneName);
            }
            else
            {
                // Play нажат в открытой сцене: остаёмся в ней.
                _stateMachine.Enter<GameplayState>();
            }
        }

        public void Exit()
        {
        }
    }
}
