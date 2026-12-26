using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Мама заглядывает за предмет и выпрямляется.
    public class PeekReveal : HidingSpotReveal
    {
        [SerializeField] private Transform _view;
        [SerializeField, Min(0f)] private float _lookDuration = 0.8f;

        public override async UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            player.SetCloseUp(true);
            await player.Camera.MoveToAsync(_view, cancellationToken);
            await UniTask.Delay(TimeSpan.FromSeconds(_lookDuration), cancellationToken: cancellationToken);
            await player.Camera.ReturnAsync(cancellationToken);
            player.SetCloseUp(false);
        }
    }
}
