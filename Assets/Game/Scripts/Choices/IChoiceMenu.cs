using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.Choices
{
    public interface IChoiceMenu
    {
        /// <summary>Показывает две кнопки и скрывает их после клика.</summary>
        UniTask<ChoiceOption> ShowAsync(string first, string second, CancellationToken cancellationToken);
    }
}
