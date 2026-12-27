using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.AppleCutting;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Pancakes;
using Game.Scripts.Tutorial;
using Game.Scripts.UI;
using VContainer.Unity;

namespace Game.Scripts.Story
{
    // Порядок эпизодов в доме. Останавливается вместе со сценой.
    public class HomeStory : IAsyncStartable
    {
        private readonly TutorialEpisode _tutorial;
        private readonly HideAndSeekEpisode _hideAndSeek;
        private readonly AppleEpisode _apple;
        private readonly PancakeEpisode _pancakes;
        private readonly HomeExitEpisode _exit;
        private readonly IScreenFade _screenFade;

        public HomeStory(TutorialEpisode tutorial, HideAndSeekEpisode hideAndSeek, AppleEpisode apple,
            PancakeEpisode pancakes, HomeExitEpisode exit, IScreenFade screenFade)
        {
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _hideAndSeek = hideAndSeek ?? throw new ArgumentNullException(nameof(hideAndSeek));
            _apple = apple ?? throw new ArgumentNullException(nameof(apple));
            _pancakes = pancakes ?? throw new ArgumentNullException(nameof(pancakes));
            _exit = exit ?? throw new ArgumentNullException(nameof(exit));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _tutorial.PlayAsync(cancellation);
                await _hideAndSeek.PlayAsync(cancellation);
                await _apple.PlayAsync(cancellation);
                await _pancakes.PlayAsync(cancellation);
                await _exit.PlayAsync(cancellation);
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена посреди эпизода. VContainer записал бы это в консоль как ошибку.
                // Интерфейс живёт дольше сцены, поэтому чёрный экран нужно снять.
                _screenFade.SetBlack(false);
            }
        }
    }
}
