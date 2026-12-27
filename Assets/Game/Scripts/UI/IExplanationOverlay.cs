using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    // Затемняет игру и поясняет игроку новое действие. Подсказка с клавишей остаётся яркой поверх затемнения.
    public interface IExplanationOverlay
    {
        UniTask ShowAsync(string text, ExplanationStyle style, CancellationToken cancellationToken);
        UniTask HideAsync(CancellationToken cancellationToken);
    }
}
