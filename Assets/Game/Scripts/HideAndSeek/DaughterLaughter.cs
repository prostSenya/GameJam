using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Хихиканье из укрытия. Дочка затихает, когда мама остановилась рядом. После «Подыграть» молчит, пока мама не отойдёт.
    public class DaughterLaughter
    {
        private readonly IAudioService _audioService;
        private readonly HideAndSeekConfig _config;
        private readonly PlayerCharacter _player;
        private readonly Vector3 _position;

        private DepartingSteps _trickSteps;
        private float _nextLaughTime;

        /// <summary>Услышал ли игрок смешок в ответ на «Подыграть».</summary>
        public bool IsTrickAnswered { get; private set; }

        public DaughterLaughter(IAudioService audioService, HideAndSeekConfig config, PlayerCharacter player, Vector3 position)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _player = player != null ? player : throw new ArgumentNullException(nameof(player));
            _position = position;
        }

        public async UniTaskVoid RunAsync(CancellationToken cancellationToken)
        {
            while (true)
            {
                if (_trickSteps != null)
                {
                    WaitForDeparture();
                }
                else if (Time.time >= _nextLaughTime && !IsMomStandingNearby())
                {
                    TryPlay(_config.Laugh);
                }

                await UniTask.NextFrame(cancellationToken);
            }
        }

        public void StartTrick()
        {
            _trickSteps = new DepartingSteps(_position, _player.Position, _config.StepLength);
        }

        /// <summary>Короткий смешок в тот момент, когда мама открывает укрытие.</summary>
        public void PlayFound()
        {
            TryPlay(_config.Laugh);
        }

        private void WaitForDeparture()
        {
            _trickSteps.Track(_player.Position);

            if (_trickSteps.Count < _config.TrickStepCount)
            {
                return;
            }

            _trickSteps = null;
            IsTrickAnswered |= TryPlay(_config.TrickLaugh);
        }

        private bool TryPlay(AudioAsset laugh)
        {
            _nextLaughTime = Time.time + _config.LaughInterval;

            if (laugh == null)
            {
                return false;
            }

            _audioService.PlayOneShotAt(laugh, _position, _config.LaughDistance);

            return true;
        }

        private bool IsMomStandingNearby()
        {
            return !_player.IsWalking && Vector3.Distance(_player.Position, _position) <= _config.QuietDistance;
        }
    }
}
