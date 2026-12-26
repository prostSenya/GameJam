using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.AppleCutting;
using Game.Scripts.HideAndSeek;
using VContainer.Unity;

namespace Game.Scripts.Story
{
    // Порядок эпизодов в доме. Останавливается вместе со сценой.
    public class HomeStory : IAsyncStartable
    {
        private readonly HideAndSeekEpisode _hideAndSeek;
        private readonly AppleEpisode _apple;

        public HomeStory(HideAndSeekEpisode hideAndSeek, AppleEpisode apple)
        {
            _hideAndSeek = hideAndSeek ?? throw new ArgumentNullException(nameof(hideAndSeek));
            _apple = apple ?? throw new ArgumentNullException(nameof(apple));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                await _hideAndSeek.PlayAsync(cancellation);
                await _apple.PlayAsync(cancellation);
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена посреди эпизода. VContainer записал бы это в консоль как ошибку.
            }
        }
    }
}
