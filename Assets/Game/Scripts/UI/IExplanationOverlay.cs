using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    // Затемняет игру и поясняет новую подсказку. Сама подсказка остаётся яркой поверх затемнения.
    public interface IExplanationOverlay
    {
        UniTask ShowAsync(string text, CancellationToken cancellationToken);
        UniTask HideAsync(CancellationToken cancellationToken);
    }
}
