using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Stairs
{
    // Дочка поскальзывается на середине спуска с крыльца. Время стоит, пока игрок не нажмёт пробел.
    public class StairsEpisode
    {
        private readonly PlayerZone _middleOfStairs;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IDialogueService _dialogues;
        private readonly IExplanationOverlay _explanation;
        private readonly IQuickTimeEvent _quickTimeEvent;

        public StairsEpisode(PlayerZone middleOfStairs, IStaticDataService staticData, IPlayerProvider playerProvider,
            IDialogueService dialogues, IExplanationOverlay explanation, IQuickTimeEvent quickTimeEvent)
        {
            _middleOfStairs = middleOfStairs != null ? middleOfStairs : throw new ArgumentNullException(nameof(middleOfStairs));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
            _quickTimeEvent = quickTimeEvent ?? throw new ArgumentNullException(nameof(quickTimeEvent));
        }

        public async UniTask PlayAsync(Daughter daughter, CancellationToken cancellationToken)
        {
            StairsConfig config = _staticData.Stairs;
            PlayerCharacter player = _playerProvider.Player;

            await _middleOfStairs.WaitForPlayerAsync(cancellationToken);

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            daughter.Fall();

            await UniTask.WhenAll(
                player.LookAtAsync(daughter.transform.position + Vector3.up * config.LookHeight, config.LookDuration, cancellationToken),
                WaitAsync(config.FreezeDelay, cancellationToken));

            await CatchAsync(config, cancellationToken);

            await UniTask.WhenAll(
                _explanation.HideAsync(cancellationToken),
                WaitAsync(config.StandUpDelay, cancellationToken));
            daughter.SetPose(DaughterPose.Standing);
            await WaitAsync(config.StandUpDuration, cancellationToken);

            player.SetLookEnabled(true);
            player.SetControlEnabled(true);
        }

        /// <summary>Разговор после падения. Мама и дочка уже могут идти дальше.</summary>
        public UniTask PlayAftermathAsync(CancellationToken cancellationToken)
        {
            return _dialogues.PlayAsync(_staticData.Stairs.CaughtDialogue, cancellationToken);
        }

        private async UniTask CatchAsync(StairsConfig config, CancellationToken cancellationToken)
        {
            Time.timeScale = 0f;

            try
            {
                await _explanation.ShowAsync(config.Explanation, ExplanationStyle.Light, cancellationToken);
                await UniTask.Delay(TimeSpan.FromSeconds(config.ButtonDelay), ignoreTimeScale: true, cancellationToken: cancellationToken);
                await _quickTimeEvent.PlayAsync(config.ButtonDuration, cancellationToken);
            }
            finally
            {
                // Сцену могут выгрузить посреди QTE, а остановленное время осталось бы и в следующей.
                Time.timeScale = 1f;
            }
        }

        private static UniTask WaitAsync(float seconds, CancellationToken cancellationToken)
        {
            return UniTask.Delay(TimeSpan.FromSeconds(seconds), cancellationToken: cancellationToken);
        }
    }
}
