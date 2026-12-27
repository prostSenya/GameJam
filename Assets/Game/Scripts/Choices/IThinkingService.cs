using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Dialogues;

namespace Game.Scripts.Choices
{
    public interface IThinkingService
    {
        /// <summary>Мама рассуждает вслух, затем игрок мышью выбирает одно из двух действий.</summary>
        UniTask<ChoiceOption> ThinkAsync(DialogueAsset thought, string first, string second,
            CancellationToken cancellationToken);
    }
}
