using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.AppleCutting;
using Game.Scripts.Chocolate;
using Game.Scripts.Evening;
using Game.Scripts.Finale;
using Game.Scripts.HideAndSeek;
using Game.Scripts.Pancakes;
using Game.Scripts.RabbitPaw;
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
        private readonly StreetExitEpisode _exit;
        private readonly EveningEpisode _evening;
        private readonly RabbitPawEpisode _rabbitPaw;
        private readonly FarewellEpisode _farewell;
        private readonly FinaleEpisode _finale;
        private readonly CreditsEpisode _credits;
        private readonly StoryProgress _progress;
        private readonly IScreenFade _screenFade;

        public HomeStory(TutorialEpisode tutorial, HideAndSeekEpisode hideAndSeek, AppleEpisode apple,
            PancakeEpisode pancakes, StreetExitEpisode exit, EveningEpisode evening, RabbitPawEpisode rabbitPaw,
            FarewellEpisode farewell, FinaleEpisode finale, CreditsEpisode credits, StoryProgress progress, IScreenFade screenFade)
        {
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _hideAndSeek = hideAndSeek ?? throw new ArgumentNullException(nameof(hideAndSeek));
            _apple = apple ?? throw new ArgumentNullException(nameof(apple));
            _pancakes = pancakes ?? throw new ArgumentNullException(nameof(pancakes));
            _exit = exit ?? throw new ArgumentNullException(nameof(exit));
            _evening = evening ?? throw new ArgumentNullException(nameof(evening));
            _rabbitPaw = rabbitPaw ?? throw new ArgumentNullException(nameof(rabbitPaw));
            _farewell = farewell ?? throw new ArgumentNullException(nameof(farewell));
            _finale = finale ?? throw new ArgumentNullException(nameof(finale));
            _credits = credits ?? throw new ArgumentNullException(nameof(credits));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            try
            {
                if (_progress.IsChocolateBought)
                {
                    await PlayFinaleAsync(cancellation);
                }
                else if (_progress.IsTrashTakenOut)
                {
                    await PlayRabbitPawAsync(cancellation);
                }
                else if (_progress.IsRabbitWon)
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
            await _exit.PlayAsync(cancellationToken);
        }

        private async UniTask PlayRabbitPawAsync(CancellationToken cancellationToken)
        {
            // Пока экран чёрный, дочка с зайцем уже ждёт у стола.
            await _evening.ReturnFromTrashAsync(_rabbitPaw.Prepare, cancellationToken);
            await _rabbitPaw.PlayAsync(cancellationToken);
            await _farewell.PlayAsync(cancellationToken);
            await _exit.PlayAsync(cancellationToken);
        }

        private async UniTask PlayFinaleAsync(CancellationToken cancellationToken)
        {
            await _finale.PlayAsync(cancellationToken);
            await _credits.PlayAsync(cancellationToken);
        }
    }
}
