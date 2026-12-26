using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    public class WardrobeReveal : HidingSpotReveal
    {
        [SerializeField] private Transform _leftDoor;
        [SerializeField] private Transform _rightDoor;
        [SerializeField, Range(0f, 180f)] private float _openAngle = 110f;
        [SerializeField, Min(0.01f)] private float _duration = 0.7f;

        public override UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(_duration, progress =>
            {
                _leftDoor.localRotation = Quaternion.Euler(0f, _openAngle * progress, 0f);
                _rightDoor.localRotation = Quaternion.Euler(0f, -_openAngle * progress, 0f);
            }, cancellationToken);
        }
    }
}
