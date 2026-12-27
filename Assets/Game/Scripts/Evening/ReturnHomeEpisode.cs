using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;

namespace Game.Scripts.Evening
{
    // Из магазина мама с дочкой попадают сразу домой, через несколько часов.
    public class ReturnHomeEpisode
    {
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly IScreenCaption _screenCaption;
        private readonly StoryProgress _progress;
        private readonly IGameStateMachine _stateMachine;

        public ReturnHomeEpisode(IStaticDataService staticData, IPlayerProvider playerProvider, IGameHud hud,
            IScreenFade screenFade, IScreenCaption screenCaption, StoryProgress progress, IGameStateMachine stateMachine)
        {
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _screenCaption = screenCaption ?? throw new ArgumentNullException(nameof(screenCaption));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            EveningConfig config = _staticData.Evening;
            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _hud.HideChapter();
            await _screenFade.FadeOutAsync(config.FadeOutDuration, cancellationToken);
            await _screenCaption.PlayAsync(config.Caption, config.CaptionDuration, cancellationToken);

            // Экран остаётся чёрным, пока дома всё не готово к вечеру. Осветлит его EveningEpisode.
            _progress.IsRabbitWon = true;
            _stateMachine.Enter<LoadSceneState, string>(SceneNames.Home);
        }
    }
}
