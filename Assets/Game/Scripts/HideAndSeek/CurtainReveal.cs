using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Собирает половинку шторы к краю карниза. Точка опоры половинки должна быть у этого края.
    public class CurtainReveal : HidingSpotReveal
    {
        [SerializeField] private Transform _drape;
        [SerializeField, Range(0.1f, 1f)] private float _gatheredWidth = 0.3f;
        [SerializeField, Min(0.01f)] private float _duration = 0.7f;

        public override UniTask PlayAsync(PlayerCharacter player, CancellationToken cancellationToken)
        {
            return SmoothTransition.RunAsync(_duration,
                progress => _drape.localScale = new Vector3(Mathf.Lerp(1f, _gatheredWidth, progress), 1f, 1f),
                cancellationToken);
        }
    }
}
