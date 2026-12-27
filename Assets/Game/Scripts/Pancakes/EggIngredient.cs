using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    public class EggIngredient : Ingredient
    {
        [SerializeField] private GameObject _wholeEgg;
        [SerializeField] private GameObject _shell;
        [SerializeField, Tooltip("Желток с белком. Стоит на своём месте в миске, до этого скрыт.")] private Transform _content;
        [SerializeField, Tooltip("Сюда, за край кадра, улетает скорлупа.")] private Transform _discardPoint;
        [SerializeField, Min(0.01f)] private float _fallDuration = 0.25f;

        private void Awake()
        {
            _shell.SetActive(false);
            _content.gameObject.SetActive(false);
        }

        public override async UniTask AddToBowlAsync(CancellationToken cancellationToken)
        {
            await ItemMotion.MoveAsync(transform, PourPoint, MoveDuration, cancellationToken);

            _wholeEgg.SetActive(false);
            _shell.SetActive(true);
            await DropContentAsync(cancellationToken);

            await ItemMotion.MoveAsync(transform, _discardPoint, MoveDuration, cancellationToken);
            gameObject.SetActive(false);
        }

        private UniTask DropContentAsync(CancellationToken cancellationToken)
        {
            var place = new Pose(_content.position, _content.rotation);

            _content.position = PourPoint.position;
            _content.gameObject.SetActive(true);

            return ItemMotion.MoveAsync(_content, place, _fallDuration, cancellationToken);
        }
    }
}
