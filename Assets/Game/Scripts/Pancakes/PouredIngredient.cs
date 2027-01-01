using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    // Молоко и мука: упаковка наклоняется над миской и возвращается на место.
    public class PouredIngredient : Ingredient
    {
        [SerializeField, Tooltip("Продукт в миске. Стоит в готовом виде, до этого скрыт.")] private Transform _portion;
        [SerializeField, Min(0.01f)] private float _pourDuration = 0.8f;

        private void Awake()
        {
            _portion.gameObject.SetActive(false);
        }

        public override async UniTask AddToBowlAsync(CancellationToken cancellationToken)
        {
            var place = new Pose(transform.position, transform.rotation);

            await ItemMotion.MoveAsync(transform, PourPoint, MoveDuration, cancellationToken);
            await GrowPortionAsync(cancellationToken);
            await ItemMotion.MoveAsync(transform, place, MoveDuration, cancellationToken);
        }

        private UniTask GrowPortionAsync(CancellationToken cancellationToken)
        {
            Vector3 fullScale = _portion.localScale;

            _portion.localScale = Vector3.zero;
            _portion.gameObject.SetActive(true);

            return SmoothTransition.RunAsync(_pourDuration, progress => _portion.localScale = fullScale * progress,
                cancellationToken);
        }
    }
}
