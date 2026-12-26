using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.Interaction
{
    // Доступен игроку только пока сценарий ждёт взаимодействия.
    public class InteractionPoint : MonoBehaviour, IInteractable
    {
        private UniTaskCompletionSource _interaction;

        public bool CanInteract => _interaction != null;
        public string Prompt { get; private set; }

        public async UniTask WaitAsync(string prompt, CancellationToken cancellationToken)
        {
            Prompt = prompt;
            _interaction = new UniTaskCompletionSource();

            try
            {
                await _interaction.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                _interaction = null;
            }
        }

        public void Interact()
        {
            _interaction?.TrySetResult();
        }
    }
}
