using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    // Записка на кухонном столе. Мама подносит её к глазам и кладёт обратно.
    public class KitchenNote : MonoBehaviour
    {
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи.")] private Transform _markerPoint;
        [SerializeField, Tooltip("Сам листок. Надпись смотрит против его оси Z.")] private Transform _paper;
        [SerializeField, Min(0.05f), Tooltip("На каком расстоянии от глаз мама держит листок, метры.")] private float _readDistance = 0.36f;
        [SerializeField, Min(0f), Tooltip("Насколько листок выше середины экрана, чтобы подсказка не закрывала текст, метры.")] private float _readHeight = 0.095f;
        [SerializeField, Min(0.01f)] private float _flightDuration = 0.5f;

        private Pose _rest;

        public InteractionPoint Interaction => _interaction;
        public Transform MarkerPoint => _markerPoint;

        private void Awake()
        {
            _rest = new Pose(_paper.position, _paper.rotation);
        }

        public UniTask BringToAsync(Transform eyes, CancellationToken cancellationToken)
        {
            var target = new Pose(eyes.position + eyes.forward * _readDistance + eyes.up * _readHeight, eyes.rotation);

            return ItemMotion.MoveAsync(_paper, target, _flightDuration, cancellationToken);
        }

        public UniTask PutBackAsync(CancellationToken cancellationToken)
        {
            return ItemMotion.MoveAsync(_paper, _rest, _flightDuration, cancellationToken);
        }
    }
}
