using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.Dialogues
{
    public interface IDialogueService
    {
        UniTask PlayAsync(DialogueAsset dialogue, CancellationToken cancellationToken);
    }
}
