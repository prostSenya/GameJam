using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Common;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Evening
{
    // Мама несёт мешок к бакам и возвращается домой.
    public class TrashEpisode
    {
        private readonly TrashStage _stage;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly IObjectiveSounds _objectiveSounds;
        private readonly StoryProgress _progress;
        private readonly IGameStateMachine _stateMachine;

        public TrashEpisode(TrashStage stage, IStaticDataService staticData, IPlayerProvider playerProvider, IGameHud hud,
            IScreenFade screenFade, IObjectiveSounds objectiveSounds, StoryProgress progress, IGameStateMachine stateMachine)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _objectiveSounds = objectiveSounds ?? throw new ArgumentNullException(nameof(objectiveSounds));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        /// <summary>Показывает улицу в сумерках. Мама ходит, как только экран осветлился.</summary>
        public async UniTask StartAsync(CancellationToken cancellationToken)
        {
            EveningConfig config = _staticData.Evening;
            PlayerCharacter player = _playerProvider.Player;

            _screenFade.SetBlack(true);
            SetPlayerEnabled(player, false);

            // StreetLighting включает дневной свет в Start, поэтому сумерки ставим после него.
            await UniTask.NextFrame(cancellationToken);
            _stage.ShowDusk();
            player.Hands.Take(_stage.TrashBag);

            await _screenFade.FadeInAsync(config.FadeInDuration, cancellationToken);
            _hud.ShowChapter(config.TrashChapterTitle);
            _hud.ShowTask(config.TrashTask, _stage.BinsMarkerPoint);
            SetPlayerEnabled(player, true);
        }

        public async UniTask ThrowAwayAsync(CancellationToken cancellationToken)
        {
            EveningConfig config = _staticData.Evening;
            TrashBin bin = await WaitForBinAsync(config.ThrowAwayPrompt, cancellationToken);

            _hud.HideTask();

            Transform bag = _playerProvider.Player.Hands.Release();
            await ItemMotion.MoveAsync(bag, bin.BagPoint, config.ThrowAwayDuration, cancellationToken, config.ThrowAwayHeight);
            bag.gameObject.SetActive(false);
        }

        public async UniTask ReturnHomeAsync(CancellationToken cancellationToken)
        {
            EveningConfig config = _staticData.Evening;
            PlayerCharacter player = _playerProvider.Player;
            Entrance home = _stage.HomeEntrance;

            _hud.ShowTask(config.ReturnHomeTask, home.MarkerPoint);
            await home.WaitForEnterAsync(player, config.EnterHomePrompt, cancellationToken);

            SetPlayerEnabled(player, false);
            _hud.HideTask();
            _hud.HideChapter();
            _objectiveSounds.PlayChapterCompleted();
            await _screenFade.FadeOutAsync(config.FadeOutDuration, cancellationToken);

            // Экран остаётся чёрным, пока дома всё не готово. Осветлит его EveningEpisode.
            _progress.IsTrashTakenOut = true;
            _stateMachine.Enter<LoadSceneState, string>(SceneNames.Home);
        }

        private static void SetPlayerEnabled(PlayerCharacter player, bool isEnabled)
        {
            player.SetControlEnabled(isEnabled);
            player.SetLookEnabled(isEnabled);
        }

        // Все баки ждут одновременно. Когда мама выбрала один, остальные становятся недоступны.
        private async UniTask<TrashBin> WaitForBinAsync(string prompt, CancellationToken cancellationToken)
        {
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            IReadOnlyList<TrashBin> bins = _stage.Bins;
            var interactions = new UniTask[bins.Count];

            for (int i = 0; i < bins.Count; i++)
            {
                interactions[i] = bins[i].Interaction.WaitAsync(prompt, waiting.Token);
            }

            int index = await UniTask.WhenAny(interactions);
            waiting.Cancel();

            return bins[index];
        }
    }
}
