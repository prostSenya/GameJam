using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.Interaction
{
    // Задуматься можно, только пока этого ждёт сценарий.
    public class ThinkPoint : MonoBehaviour, IThinkable
    {
        private UniTaskCompletionSource _thought;

        public bool CanThink => _thought != null;

        public async UniTask WaitAsync(CancellationToken cancellationToken)
        {
            _thought = new UniTaskCompletionSource();

            try
            {
                await _thought.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                _thought = null;
            }
        }

        public void Think()
        {
            _thought?.TrySetResult();
        }
    }
}
