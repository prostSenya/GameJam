using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Scripts.Infrastructure.SceneManagement
{
    public class SceneLoader : ISceneLoader
    {
        public string ActiveSceneName => SceneManager.GetActiveScene().name;

        public async UniTask LoadAsync(string sceneName, CancellationToken cancellationToken)
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

            if (operation == null)
            {
                throw new InvalidOperationException($"Сцены '{sceneName}' нет в списке сборки.");
            }

            await operation.ToUniTask(cancellationToken: cancellationToken);
        }
    }
}
