using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Shop;
using Game.Scripts.UI;

namespace Game.Scripts.ClawGame
{
    // Мама достаёт зайца из автомата, трогает его ухо и отдаёт дочке.
    public class ClawGameEpisode
    {
        private readonly ClawMachine _machine;
        private readonly ShopCounter _counter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IExplanationOverlay _explanation;
        private readonly IQuickTimeEvent _quickTimeEvent;
        private readonly IObjectiveSounds _objectiveSounds;

        public ClawGameEpisode(ClawMachine machine, ShopCounter counter, IStaticDataService staticData,
            IDialogueService dialogues, IPlayerProvider playerProvider, IGameHud hud, IExplanationOverlay explanation,
            IQuickTimeEvent quickTimeEvent, IObjectiveSounds objectiveSounds)
        {
            _machine = machine != null ? machine : throw new ArgumentNullException(nameof(machine));
            _counter = counter != null ? counter : throw new ArgumentNullException(nameof(counter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
            _quickTimeEvent = quickTimeEvent ?? throw new ArgumentNullException(nameof(quickTimeEvent));
            _objectiveSounds = objectiveSounds ?? throw new ArgumentNullException(nameof(objectiveSounds));
        }

        public async UniTask PlayAsync(Daughter daughter, CancellationToken cancellationToken)
        {
            ClawGameConfig config = _staticData.ClawGame;
            PlayerCharacter player = _playerProvider.Player;

            _hud.ShowTask(config.Task, _machine.MarkerPoint);
            await _machine.Interaction.WaitAsync(config.PlayPrompt, cancellationToken);
            _hud.HideTaskTarget();

            ClawPrize prize = await WinAsync(config, player, cancellationToken);

            await TouchEarAsync(config, player, prize, cancellationToken);
            await GiveAsync(config, player, daughter, prize, cancellationToken);
            _objectiveSounds.PlayChapterCompleted();
        }

        private async UniTask<ClawPrize> WinAsync(ClawGameConfig config, PlayerCharacter player,
            CancellationToken cancellationToken)
        {
            player.SetControlEnabled(false);
            player.SetCloseUp(true);
            player.Hands.PutInto(_machine.BagStorage);

            // Пояснение и субтитры занимают одно место на экране.
            await UniTask.WhenAll(
                player.Camera.MoveToAsync(_machine.View, cancellationToken),
                _dialogues.PlayAsync(config.StartDialogue, cancellationToken));

            UniTask explanation = _explanation.ShowUntilAsync(config.Explanation, () => _machine.HasMovedClaw, cancellationToken);
            ClawPrize prize = await GrabAsync(config, cancellationToken);

            await explanation;
            await _machine.DeliverAsync(prize, cancellationToken);
            _hud.HideTask();

            await player.Camera.ReturnAsync(cancellationToken);
            player.SetCloseUp(false);
            await player.Hands.TakeAsync(prize.transform, config.TakeDuration, cancellationToken);

            return prize;
        }

        // Проиграть нельзя: после нескольких промахов клешня сама находит зайца.
        private async UniTask<ClawPrize> GrabAsync(ClawGameConfig config, CancellationToken cancellationToken)
        {
            int misses = 0;

            while (true)
            {
                _hud.ShowHint(config.LowerHint);
                ClawPrize prize = await _machine.AimAsync(cancellationToken);
                _hud.HideHint();

                if (prize == null && misses >= config.MissesBeforeHelp)
                {
                    prize = _machine.FindNearestPrize();
                }

                if (prize != null)
                {
                    await _machine.LowerOntoAsync(prize, cancellationToken);
                    await _quickTimeEvent.PlayAsync(config.ButtonDuration, cancellationToken);

                    return prize;
                }

                misses++;
                await _machine.MissAsync(cancellationToken);
            }
        }

        private async UniTask TouchEarAsync(ClawGameConfig config, PlayerCharacter player, ClawPrize prize,
            CancellationToken cancellationToken)
        {
            // Мама стоит на месте, но может осмотреться.
            player.SetControlEnabled(true);
            player.SetMovementEnabled(false);

            await _dialogues.PlayAsync(config.EarsDialogue, cancellationToken);

            player.SetFocus(prize.Ear);
            await prize.Ear.WaitAsync(config.TouchEarPrompt, cancellationToken);
            player.SetFocus(null);

            prize.PlaySnow();
            await UniTask.Delay(TimeSpan.FromSeconds(config.SnowDuration), cancellationToken: cancellationToken);
            await _dialogues.PlayAsync(config.SoftEarsDialogue, cancellationToken);
        }

        private async UniTask GiveAsync(ClawGameConfig config, PlayerCharacter player, Daughter daughter, ClawPrize prize,
            CancellationToken cancellationToken)
        {
            player.SetLookEnabled(false);
            await UniTask.WhenAll(
                player.LookAtAsync(daughter.HandPoint.position, config.LookDuration, cancellationToken),
                daughter.TurnToAsync(player.Position - daughter.transform.position, cancellationToken));

            player.Hands.PutInto(daughter.HandPoint);
            daughter.SetCarrying(true);
            player.Hands.Take(_counter.Order);
            player.SetLookEnabled(true);

            await _dialogues.PlayAsync(config.CarryDialogue, cancellationToken);
            player.SetMovementEnabled(true);
        }
    }
}
