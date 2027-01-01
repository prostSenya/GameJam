using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Evening;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Stairs;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Chocolate
{
    // Мама одна идёт вечером в магазин и возвращается с шоколадом.
    public class ChocolateRoadEpisode
    {
        private readonly ChocolateRoadStage _stage;
        private readonly FallEpisode _fall;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly IGameStateMachine _stateMachine;

        public ChocolateRoadEpisode(ChocolateRoadStage stage, FallEpisode fall, IStaticDataService staticData,
            IPlayerProvider playerProvider, IGameHud hud, IScreenFade screenFade, IGameStateMachine stateMachine)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _fall = fall ?? throw new ArgumentNullException(nameof(fall));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public async UniTask GoToShopAsync(CancellationToken cancellationToken)
        {
            ChocolateConfig config = _staticData.Chocolate;

            HideStreet();
            await ShowStreetAsync(config, cancellationToken);

            _hud.ShowTask(config.BuyTask, _stage.ShopEntrance.MarkerPoint);
            await EnterAsync(_stage.ShopEntrance, _staticData.Shop.EnterPrompt, SceneNames.Shop, cancellationToken);
        }

        public async UniTask ReturnHomeAsync(CancellationToken cancellationToken)
        {
            EveningConfig evening = _staticData.Evening;
            PlayerCharacter player = _playerProvider.Player;

            HideStreet();
            player.Teleport(_stage.ShopExitPoint);
            _stage.Chocolate.gameObject.SetActive(true);
            player.Hands.Take(_stage.Chocolate);
            await ShowStreetAsync(_staticData.Chocolate, cancellationToken);

            _hud.ShowTask(evening.ReturnHomeTask, _stage.HomeEntrance.MarkerPoint);
            await _fall.PlayAsync(cancellationToken);

            _hud.ShowTask(evening.ReturnHomeTask, _stage.HomeEntrance.MarkerPoint);
            await EnterAsync(_stage.HomeEntrance, evening.EnterHomePrompt, SceneNames.Home, cancellationToken);
        }

        private void HideStreet()
        {
            _screenFade.SetBlack(true);
            SetPlayerEnabled(false);
        }

        private async UniTask ShowStreetAsync(ChocolateConfig config, CancellationToken cancellationToken)
        {
            // StreetLighting включает дневной свет в Start, поэтому сумерки ставим после него.
            await UniTask.NextFrame(cancellationToken);
            _stage.ShowEvening(config);

            await _screenFade.FadeInAsync(config.FadeInDuration, cancellationToken);
            _hud.ShowChapter(config.RoadChapterTitle);
            SetPlayerEnabled(true);
        }

        // Экран остаётся чёрным, пока в следующей сцене всё не готово. Осветлит его её первый эпизод.
        private async UniTask EnterAsync(Entrance entrance, string prompt, string sceneName, CancellationToken cancellationToken)
        {
            await entrance.WaitForEnterAsync(_playerProvider.Player, prompt, cancellationToken);

            SetPlayerEnabled(false);
            _hud.HideTask();
            _hud.HideChapter();
            await _screenFade.FadeOutAsync(_staticData.Chocolate.FadeOutDuration, cancellationToken);
            _stateMachine.Enter<LoadSceneState, string>(sceneName);
        }

        private void SetPlayerEnabled(bool isEnabled)
        {
            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(isEnabled);
            player.SetLookEnabled(isEnabled);
        }
    }
}
