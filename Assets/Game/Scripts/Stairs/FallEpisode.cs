using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Stairs
{
    // Вечером мама падает на той же ступеньке. Удержаться нельзя: ни подсказки, ни пробела, ни замедления.
    public class FallEpisode
    {
        private readonly PlayerZone _middleOfStairs;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IDialogueService _dialogues;
        private readonly IAudioService _audioService;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;

        public FallEpisode(PlayerZone middleOfStairs, IStaticDataService staticData, IPlayerProvider playerProvider,
            IDialogueService dialogues, IAudioService audioService, IGameHud hud, IScreenFade screenFade)
        {
            _middleOfStairs = middleOfStairs != null ? middleOfStairs : throw new ArgumentNullException(nameof(middleOfStairs));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
        }

        /// <summary>Ждёт маму на ступеньке. Заканчивается, когда она встала и договорила.</summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            StairsConfig config = _staticData.Stairs;
            PlayerCharacter player = _playerProvider.Player;

            await _middleOfStairs.WaitForPlayerAsync(cancellationToken);

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            await player.Camera.TiltAsync(config.FallRoll, config.FallDrop, config.FallDuration, cancellationToken);
            await BlackOutAsync(config, cancellationToken);

            await UniTask.WhenAll(
                _screenFade.FadeInAsync(config.WakeUpDuration, cancellationToken),
                player.Camera.TiltAsync(0f, 0f, config.RiseDuration, cancellationToken));
            await _dialogues.PlayAsync(config.FallDialogue, cancellationToken);

            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        // Удар: сразу темно и тихо.
        private async UniTask BlackOutAsync(StairsConfig config, CancellationToken cancellationToken)
        {
            _screenFade.SetBlack(true);
            _hud.HideTask();
            _hud.HideChapter();

            if (config.FallHitSound != null)
            {
                _audioService.PlayOneShot(config.FallHitSound);
                await UniTask.Delay(TimeSpan.FromSeconds(config.FallHitSound.MaxDuration), cancellationToken: cancellationToken);
            }

            _audioService.SetMuted(true);

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(config.FallSilenceDuration), cancellationToken: cancellationToken);
            }
            finally
            {
                _audioService.SetMuted(false);
            }
        }
    }
}
