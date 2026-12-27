using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Common;
using Game.Scripts.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Game.Scripts.ClawGame
{
    // Автомат с игрушками. Клешнёй управляет игрок, а когда опускать и что считать удачей, решает ClawGameEpisode.
    public class ClawMachine : MonoBehaviour
    {
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи.")] private Transform _markerPoint;
        [SerializeField, Tooltip("Отсюда, изнутри автомата, камера смотрит на игрушки сверху.")] private Transform _view;
        [SerializeField, Tooltip("Выключенный объект. Здесь лежит пакет, пока мама играет.")] private Transform _bagStorage;

        [Header("Игрушки")]
        [SerializeField] private ClawArm _arm;
        [SerializeField, Tooltip("Розовые зайцы. Остальные игрушки достать нельзя.")] private ClawPrize[] _prizes = new ClawPrize[0];
        [SerializeField, Min(0f), Tooltip("На каком расстоянии по горизонтали от клешни заяц считается пойманным, метры.")] private float _grabRadius = 0.08f;
        [SerializeField, Tooltip("До этой высоты клешня опускается мимо зайца.")] private Transform _missPoint;

        [Header("Выдача")]
        [SerializeField, Tooltip("Над лотком. Здесь клешня отпускает зайца.")] private Transform _dropPoint;
        [SerializeField, Tooltip("Дно лотка, откуда мама берёт зайца.")] private Transform _trayPoint;
        [SerializeField, Min(0.01f)] private float _fallDuration = 0.45f;

        [Header("Управление")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _lowerAction;

        [Header("Звук")]
        [SerializeField] private AudioAsset _buttonSound;
        [SerializeField] private AudioAsset _missSound;
        [SerializeField] private AudioAsset _fallSound;
        [SerializeField] private AudioAsset _winSound;

        private IAudioService _audioService;

        public InteractionPoint Interaction => _interaction;
        public Transform MarkerPoint => _markerPoint;
        public Transform View => _view;
        public Transform BagStorage => _bagStorage;

        /// <summary>Игрок уже сдвинул клешню или сразу опустил её.</summary>
        public bool HasMovedClaw { get; private set; }

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

        /// <summary>Игрок водит клешнёй, пока не решит её опустить. Возвращает зайца под клешнёй или null.</summary>
        public async UniTask<ClawPrize> AimAsync(CancellationToken cancellationToken)
        {
            ClawPrize aimed = null;

            _moveAction.action.Enable();
            _lowerAction.action.Enable();

            try
            {
                do
                {
                    await UniTask.NextFrame(cancellationToken);

                    Vector2 input = _moveAction.action.ReadValue<Vector2>();

                    HasMovedClaw |= input != Vector2.zero;
                    _arm.Steer(GetDirection(input));

                    ClawPrize prize = FindPrizeUnderClaw();

                    if (prize != aimed)
                    {
                        SetAimed(aimed, false);
                        SetAimed(prize, true);
                        aimed = prize;
                    }
                }
                while (!_lowerAction.action.WasPressedThisFrame());
            }
            finally
            {
                _moveAction.action.Disable();
                _lowerAction.action.Disable();
                SetAimed(aimed, false);
            }

            HasMovedClaw = true;
            _arm.Steer(Vector3.zero);
            _audioService.PlayOneShot(_buttonSound);

            return aimed;
        }

        public ClawPrize FindNearestPrize()
        {
            ClawPrize nearest = _prizes[0];

            foreach (ClawPrize prize in _prizes)
            {
                if (GetDistance(prize) < GetDistance(nearest))
                {
                    nearest = prize;
                }
            }

            return nearest;
        }

        /// <summary>Клешня раскрыта вокруг зайца и ждёт, схватит ли его игрок.</summary>
        public async UniTask LowerOntoAsync(ClawPrize prize, CancellationToken cancellationToken)
        {
            await _arm.MoveOverAsync(prize.Center.position, cancellationToken);
            await _arm.LowerToAsync(prize.Center.position, cancellationToken);
        }

        public async UniTask MissAsync(CancellationToken cancellationToken)
        {
            await _arm.LowerToAsync(_missPoint.position, cancellationToken);
            await _arm.CloseAsync(cancellationToken);
            _audioService.PlayOneShot(_missSound);
            await _arm.RaiseAsync(cancellationToken);
            await _arm.OpenAsync(cancellationToken);
        }

        /// <summary>Клешня сжимает зайца, несёт к выдаче и отпускает.</summary>
        public async UniTask DeliverAsync(ClawPrize prize, CancellationToken cancellationToken)
        {
            Transform parent = prize.transform.parent;

            await _arm.CloseAsync(cancellationToken);
            prize.transform.SetParent(_arm.Grip, true);
            await _arm.RaiseAsync(cancellationToken);
            await _arm.MoveOverAsync(_dropPoint.position, cancellationToken);

            prize.transform.SetParent(parent, true);
            _audioService.PlayOneShot(_fallSound);
            await UniTask.WhenAll(
                _arm.OpenAsync(cancellationToken),
                ItemMotion.MoveAsync(prize.transform, _trayPoint, _fallDuration, cancellationToken));
            _audioService.PlayOneShot(_winSound);
        }

        private static void SetAimed(ClawPrize prize, bool isAimed)
        {
            // При выгрузке сцены заяц может исчезнуть раньше, чем остановится мини-игра.
            if (prize != null)
            {
                prize.SetAimed(isAimed);
            }
        }

        // W — вверх по экрану, D — вправо, как бы ни стояла камера.
        private Vector3 GetDirection(Vector2 input)
        {
            Vector2 direction = Vector2.ClampMagnitude(input, 1f);
            Vector3 up = Vector3.Cross(_view.right, Vector3.up);

            return _view.right * direction.x + up * direction.y;
        }

        private ClawPrize FindPrizeUnderClaw()
        {
            ClawPrize nearest = FindNearestPrize();

            return GetDistance(nearest) <= _grabRadius ? nearest : null;
        }

        private float GetDistance(ClawPrize prize)
        {
            return Vector3.ProjectOnPlane(prize.Center.position - _arm.Grip.position, Vector3.up).magnitude;
        }
    }
}
