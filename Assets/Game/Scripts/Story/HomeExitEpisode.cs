using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Doors;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Player;
using Game.Scripts.UI;

namespace Game.Scripts.Story
{
    // Мама открывает входную дверь и выходит из квартиры.
    public class HomeExitEpisode
    {
        // Короче, чем открывается дверь: за ней пустота, игрок не должен её увидеть.
        private const float FadeDuration = 0.4f;

        private readonly Door _entranceDoor;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly IScreenFade _screenFade;
        private readonly IGameStateMachine _stateMachine;

        public HomeExitEpisode(Door entranceDoor, IPlayerProvider playerProvider, IGameHud hud, IScreenFade screenFade,
            IGameStateMachine stateMachine)
        {
            _entranceDoor = entranceDoor != null ? entranceDoor : throw new ArgumentNullException(nameof(entranceDoor));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _screenFade = screenFade ?? throw new ArgumentNullException(nameof(screenFade));
            _stateMachine = stateMachine ?? throw new ArgumentNullException(nameof(stateMachine));
        }

        /// <summary>Днём за дверью начинается улица.</summary>
        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            await LeaveAsync(cancellationToken);

            // Дальше экран закрывает чёрная заставка загрузки, поэтому затемнение можно снять.
            _stateMachine.Enter<LoadSceneState, string>(SceneNames.Street);
            _screenFade.SetBlack(false);
        }

        /// <summary>Отпирает дверь и ждёт, пока мама её откроет. Экран остаётся чёрным.</summary>
        public async UniTask LeaveAsync(CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _entranceDoor.SetLocked(false);
            await UniTask.WaitUntil(() => _entranceDoor.IsOpen, cancellationToken: cancellationToken);
            _entranceDoor.SetLocked(true);

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            _hud.HideTask();
            _hud.HideChapter();
            await _screenFade.FadeOutAsync(FadeDuration, cancellationToken);
        }
    }
}
