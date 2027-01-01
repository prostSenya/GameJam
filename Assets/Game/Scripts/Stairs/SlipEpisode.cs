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
    // В сумерках на той же ступеньке скользит мама. Время не останавливается, на пробел есть одна попытка.
    public class SlipEpisode
    {
        private readonly PlayerZone _middleOfStairs;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IDialogueService _dialogues;
        private readonly IAudioService _audioService;
        private readonly IQuickTimeEvent _quickTimeEvent;
        private readonly IGameHud _hud;

        public SlipEpisode(PlayerZone middleOfStairs, IStaticDataService staticData, IPlayerProvider playerProvider,
            IDialogueService dialogues, IAudioService audioService, IQuickTimeEvent quickTimeEvent, IGameHud hud)
        {
            _middleOfStairs = middleOfStairs != null ? middleOfStairs : throw new ArgumentNullException(nameof(middleOfStairs));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _quickTimeEvent = quickTimeEvent ?? throw new ArgumentNullException(nameof(quickTimeEvent));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            StairsConfig config = _staticData.Stairs;
            PlayerCharacter player = _playerProvider.Player;

            await _middleOfStairs.WaitForPlayerAsync(cancellationToken);

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);

            if (!await TryHoldAsync(config, player, cancellationToken))
            {
                await GrabRailingAsync(config, player, cancellationToken);
            }

            await player.Camera.TiltAsync(0f, 0f, config.RecoverDuration, cancellationToken);
            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        /// <summary>Мама ворчит себе под нос. Она уже может идти дальше.</summary>
        public UniTask PlayAftermathAsync(CancellationToken cancellationToken)
        {
            return _dialogues.PlayAsync(_staticData.Stairs.SlipDialogue, cancellationToken);
        }

        // Камера клонится всё время, пока игра ждёт пробел.
        private async UniTask<bool> TryHoldAsync(StairsConfig config, PlayerCharacter player, CancellationToken cancellationToken)
        {
            using var slipping = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            _hud.ShowHint(config.HoldHint);

            try
            {
                player.Camera.TiltAsync(config.SlipRoll, config.SlipDrop, config.HoldDuration, slipping.Token)
                    .SuppressCancellationThrow()
                    .Forget();

                return await _quickTimeEvent.WaitForPressAsync(config.HoldDuration, cancellationToken);
            }
            finally
            {
                slipping.Cancel();
                _hud.HideHint();
            }
        }

        private UniTask GrabRailingAsync(StairsConfig config, PlayerCharacter player, CancellationToken cancellationToken)
        {
            if (config.BagHitSound != null)
            {
                _audioService.PlayOneShot(config.BagHitSound);
            }

            // Пакет касается ступеньки в тот момент, когда мама повисла на перилах.
            return UniTask.WhenAll(
                player.Camera.TiltAsync(config.GrabRoll, config.GrabDrop, config.GrabDuration, cancellationToken),
                player.Hands.JerkAsync(config.BagDrop, config.GrabDuration * 2f, cancellationToken));
        }
    }
}
