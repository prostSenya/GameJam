using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    // Сковорода и всё рядом с ней. Половник и лопатка двигаются сами. Когда что делать, решает PancakeFrying.
    public class FryingPan : MonoBehaviour
    {
        [SerializeField] private ScenePointer _pointer;
        [SerializeField, Tooltip("Лежит в слое Ignore Raycast, чтобы не мешать взаимодействию по E.")] private Collider _clickArea;
        [SerializeField, Tooltip("Отсюда камера смотрит на сковороду.")] private Transform _view;
        [SerializeField, Tooltip("Сюда мама ставит миску с тестом.")] private Transform _bowlPoint;

        [Header("Блин")]
        [SerializeField] private Pancake _pancakePrefab;
        [SerializeField] private Transform _pancakePoint;
        [SerializeField, Tooltip("Места готовых блинов на тарелке, снизу вверх.")] private Transform[] _plateSlots = new Transform[0];
        [SerializeField, Tooltip("Сюда, за край кадра, улетают ком и подгоревшие блины.")] private Transform _discardPoint;
        [SerializeField, Min(0.01f)] private float _pourDuration = 0.8f;
        [SerializeField, Min(0.01f)] private float _flipDuration = 0.5f;
        [SerializeField, Min(0f)] private float _flipHeight = 0.16f;
        [SerializeField, Min(0.01f)] private float _flightDuration = 0.5f;
        [SerializeField, Min(0f)] private float _flightHeight = 0.12f;

        [Header("Половник")]
        [SerializeField] private Transform _ladle;
        [SerializeField, Tooltip("Внутри миски с тестом.")] private Transform _ladleDipPoint;
        [SerializeField, Tooltip("Над сковородой, с наклоном.")] private Transform _ladlePourPoint;

        [Header("Лопатка")]
        [SerializeField] private Transform _spatula;
        [SerializeField, Tooltip("Под правым краем блина.")] private Transform _spatulaUnderPoint;
        [SerializeField, Tooltip("Поднята, когда блин переворачивается или снимается.")] private Transform _spatulaRaisedPoint;
        [SerializeField, Min(0.01f)] private float _toolDuration = 0.25f;

        [Header("Эффекты")]
        [SerializeField] private ParticleSystem _steam;
        [SerializeField] private ParticleSystem _smoke;
        [SerializeField, Tooltip("Добавляется к дыму, когда блин подгорел.")] private ParticleSystem _burntSmoke;
        [SerializeField, Tooltip("Шипение. Включено, пока на сковороде что-то жарится.")] private GameObject _sizzle;

        private Pose _ladleRest;
        private Pose _spatulaRest;
        private int _servedPancakes;
        private CancellationTokenSource _spatulaMotion;

        public Transform View => _view;
        public Transform BowlPoint => _bowlPoint;

        private void Awake()
        {
            _ladleRest = new Pose(_ladle.position, _ladle.rotation);
            _spatulaRest = new Pose(_spatula.position, _spatula.rotation);
            _sizzle.SetActive(false);
        }

        private void OnDestroy()
        {
            _spatulaMotion?.Dispose();
        }

        public bool IsClicked(Camera view)
        {
            return _pointer.IsClicked(_clickArea, view);
        }

        public UniTask WaitForClickAsync(Camera view, CancellationToken cancellationToken)
        {
            return _pointer.WaitForClickAsync(_clickArea, view, cancellationToken);
        }

        public async UniTask<Pancake> PourAsync(CancellationToken cancellationToken)
        {
            await ItemMotion.MoveAsync(_ladle, _ladleDipPoint, _toolDuration, cancellationToken);
            await ItemMotion.MoveAsync(_ladle, _ladlePourPoint, _toolDuration, cancellationToken, _flightHeight);

            Pancake pancake = Instantiate(_pancakePrefab, _pancakePoint);

            _sizzle.SetActive(true);
            await pancake.SpreadAsync(_pourDuration, cancellationToken);

            ItemMotion.MoveAsync(_ladle, _ladleRest, _toolDuration, cancellationToken).Forget();

            return pancake;
        }

        public void ShowStage(FryingStage stage)
        {
            SetPlaying(_steam, stage is FryingStage.Ready or FryingStage.Darkening);
            SetPlaying(_smoke, stage is FryingStage.Smoking or FryingStage.Burnt);
            SetPlaying(_burntSmoke, stage == FryingStage.Burnt);
        }

        /// <summary>Мама заглядывает под блин и опускает край обратно.</summary>
        public async UniTask LiftEdgeAsync(Pancake pancake, CancellationToken cancellationToken)
        {
            await UniTask.WhenAll(
                MoveSpatulaAsync(_spatulaUnderPoint, cancellationToken),
                pancake.LiftEdgeAsync(cancellationToken));
            await ReturnSpatulaAsync(cancellationToken);
        }

        public async UniTask FlipAsync(Pancake pancake, bool isCrumpled, CancellationToken cancellationToken)
        {
            await TakeWithSpatulaAsync(pancake, cancellationToken);
            await UniTask.WhenAll(
                MoveSpatulaAsync(_spatulaRaisedPoint, cancellationToken),
                pancake.FlipAsync(_flipDuration, _flipHeight, isCrumpled, cancellationToken));
            ReturnSpatulaAsync(cancellationToken).Forget();
        }

        public async UniTask ServeAsync(Pancake pancake, CancellationToken cancellationToken)
        {
            await RemoveAsync(pancake, _plateSlots[_servedPancakes], cancellationToken);
            pancake.transform.SetParent(_plateSlots[_servedPancakes], true);
            _servedPancakes++;
        }

        public async UniTask DiscardAsync(Pancake pancake, CancellationToken cancellationToken)
        {
            await RemoveAsync(pancake, _discardPoint, cancellationToken);
            Destroy(pancake.gameObject);
        }

        private static void SetPlaying(ParticleSystem effect, bool isPlaying)
        {
            if (isPlaying && !effect.isEmitting)
            {
                effect.Play();
            }
            else if (!isPlaying && effect.isEmitting)
            {
                effect.Stop();
            }
        }

        private async UniTask RemoveAsync(Pancake pancake, Transform target, CancellationToken cancellationToken)
        {
            await TakeWithSpatulaAsync(pancake, cancellationToken);
            _sizzle.SetActive(false);
            await UniTask.WhenAll(
                MoveSpatulaAsync(_spatulaRaisedPoint, cancellationToken),
                ItemMotion.MoveAsync(pancake.transform, target, _flightDuration, cancellationToken, _flightHeight));
            ReturnSpatulaAsync(cancellationToken).Forget();
        }

        private async UniTask TakeWithSpatulaAsync(Pancake pancake, CancellationToken cancellationToken)
        {
            ShowStage(FryingStage.Raw);

            // Игрок мог кликнуть, пока мама ещё опускает край.
            await UniTask.WaitWhile(() => pancake.IsLifted, cancellationToken: cancellationToken);
            await MoveSpatulaAsync(_spatulaUnderPoint, cancellationToken);
        }

        private UniTask MoveSpatulaAsync(Transform target, CancellationToken cancellationToken)
        {
            return MoveSpatulaAsync(new Pose(target.position, target.rotation), cancellationToken);
        }

        private UniTask ReturnSpatulaAsync(CancellationToken cancellationToken)
        {
            return MoveSpatulaAsync(_spatulaRest, cancellationToken);
        }

        // Лопатка может понадобиться раньше, чем вернётся на место. Новое движение отменяет предыдущее.
        private UniTask MoveSpatulaAsync(Pose target, CancellationToken cancellationToken)
        {
            _spatulaMotion?.Cancel();
            _spatulaMotion?.Dispose();
            _spatulaMotion = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            return ItemMotion.MoveAsync(_spatula, target, _toolDuration, _spatulaMotion.Token);
        }
    }
}
