using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.SceneManagement;

namespace Game.Scripts.Infrastructure.StateMachine.States
{
    public class LoadSceneState : IPayloadedState<string>
    {
        private readonly IGameStateMachine _stateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly ILoadingCurtain _loadingCurtain;

        private CancellationTokenSource _cancellation;

        public LoadSceneState(IGameStateMachine stateMachine, ISceneLoader sceneLoader, ILoadingCurtain loadingCurtain)
        {
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _loadingCurtain = loadingCurtain ?? throw new ArgumentNullException(nameof(loadingCurtain));
        }

        public void Enter(string sceneName)
        {
            _cancellation = new CancellationTokenSource();
            _loadingCurtain.Show();

            LoadAsync(sceneName, _cancellation.Token).Forget();
        }

        public void Exit()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
            _loadingCurtain.Hide();
        }

        private async UniTaskVoid LoadAsync(string sceneName, CancellationToken cancellationToken)
        {
            await _sceneLoader.LoadAsync(sceneName, cancellationToken);

            _stateMachine.Enter<GameplayState>();
        }
    }
}
