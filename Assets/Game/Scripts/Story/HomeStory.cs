using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.AppleCutting;
using Game.Scripts.Evening;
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
        private readonly EveningEpisode _evening;
        private readonly StoryProgress _progress;
        private readonly IScreenFade _screenFade;

        public HomeStory(TutorialEpisode tutorial, HideAndSeekEpisode hideAndSeek, AppleEpisode apple,
            PancakeEpisode pancakes, HomeExitEpisode exit, EveningEpisode evening, StoryProgress progress,
            IScreenFade screenFade)
        {
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _hideAndSeek = hideAndSeek ?? throw new ArgumentNullException(nameof(hideAndSeek));
            _apple = apple ?? throw new ArgumentNullException(nameof(apple));
            _pancakes = pancakes ?? throw new ArgumentNullException(nameof(pancakes));
            _exit = exit ?? throw new ArgumentNullException(nameof(exit));
            _evening = evening ?? throw new ArgumentNullException(nameof(evening));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                if (_progress.IsRabbitWon)
                {
                    await PlayEveningAsync(cancellation);
                }
                else
                {
                    await PlayDayAsync(cancellation);
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Сцена выгружена посреди эпизода. VContainer записал бы это в консоль как ошибку.
                // Интерфейс живёт дольше сцены, поэтому чёрный экран нужно снять.
                _screenFade.SetBlack(false);
            }
        }

        private async UniTask PlayDayAsync(CancellationToken cancellationToken)
        {
            await _tutorial.PlayAsync(cancellationToken);
            await _hideAndSeek.PlayAsync(cancellationToken);
            await _apple.PlayAsync(cancellationToken);
            await _pancakes.PlayAsync(cancellationToken);
            await _exit.PlayAsync(cancellationToken);
        }

        private async UniTask PlayEveningAsync(CancellationToken cancellationToken)
        {
            await _evening.StartAsync(cancellationToken);
            await _pancakes.CookAgainAsync(cancellationToken);
            await _evening.TakeTrashAsync(cancellationToken);

            // Экран остаётся чёрным: улица в сумерках ещё не сделана, она продолжит историю отсюда.
            await UniTask.WhenAll(
                _evening.TalkAboutTrashAsync(cancellationToken),
                _exit.LeaveAsync(cancellationToken));
        }
    }
}
