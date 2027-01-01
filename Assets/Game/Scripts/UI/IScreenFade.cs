using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Scripts.UI
{
    // Затемнение лежит под остальным интерфейсом, поэтому субтитры видны поверх чёрного экрана.
    public interface IScreenFade
    {
        void SetBlack(bool isBlack);
        UniTask FadeOutAsync(float duration, CancellationToken cancellationToken);
        UniTask FadeInAsync(float duration, CancellationToken cancellationToken);
    }
}
