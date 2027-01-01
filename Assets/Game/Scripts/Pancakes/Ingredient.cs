using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Highlighting;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    // Продукт для теста. Ждёт клика и сам оказывается в миске.
    public abstract class Ingredient : MonoBehaviour
    {
        [SerializeField, Tooltip("Лежит в слое Ignore Raycast, чтобы не мешать взаимодействию по E.")] private Collider _clickArea;
        [SerializeField] private Highlight _highlight;
        [SerializeField, Tooltip("Здесь продукт висит над миской.")] private Transform _pourPoint;
        [SerializeField, Min(0.01f)] private float _moveDuration = 0.45f;

        protected Transform PourPoint => _pourPoint;
        protected float MoveDuration => _moveDuration;

        public async UniTask WaitForClickAsync(ScenePointer pointer, Camera view, CancellationToken cancellationToken)
        {
            _highlight.SetState(HighlightState.Strong);
            await pointer.WaitForClickAsync(_clickArea, view, cancellationToken);
            _highlight.SetState(HighlightState.None);
        }

        public abstract UniTask AddToBowlAsync(CancellationToken cancellationToken);
    }
}
