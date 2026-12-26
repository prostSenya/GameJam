using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.Infrastructure.SceneManagement
{
    public interface ISceneLoader
    {
        string ActiveSceneName { get; }

        UniTask LoadAsync(string sceneName, CancellationToken cancellationToken);
    }
}
