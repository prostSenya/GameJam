using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    public interface IQuickTimeEvent
    {
        /// <summary>Ждёт пробел, пока кольцо зелёное. Если игрок нажал рано, поздно или не нажал, кольцо сужается заново.</summary>
        /// <param name="duration">За сколько секунд кольцо сужается до точки. Остановка времени в игре на него не влияет.</param>
        UniTask PlayAsync(float duration, CancellationToken cancellationToken);

        /// <summary>Одна попытка нажать пробел без кольца. Возвращает false, если игрок не успел за duration секунд.</summary>
        UniTask<bool> WaitForPressAsync(float duration, CancellationToken cancellationToken);
    }
}
