using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Scripts.Dialogues
{
    public interface IDialogueService
    {
        bool IsPlaying { get; }

        /// <summary>Ждёт, пока закончится текущая реплика. После этого можно сразу начинать следующую.</summary>
        UniTask WaitForSilenceAsync(CancellationToken cancellationToken);

        UniTask PlayAsync(DialogueAsset dialogue, CancellationToken cancellationToken);

        /// <summary>Голос звучит из точки сцены, например из-за двери.</summary>
        UniTask PlayFromAsync(DialogueAsset dialogue, Vector3 voicePosition, CancellationToken cancellationToken);
    }
}
