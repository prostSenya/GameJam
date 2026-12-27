using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    public interface IScreenCaption
    {
        /// <summary>Плавно показывает надпись в центре экрана и убирает её. Всё вместе занимает duration секунд.</summary>
        UniTask PlayAsync(string text, float duration, CancellationToken cancellationToken);
    }
}
