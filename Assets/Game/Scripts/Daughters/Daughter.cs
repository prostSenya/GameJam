using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using Game.Scripts.Doors;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using UnityEngine;
using UnityEngine.AI;

namespace Game.Scripts.Daughters
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Daughter : MonoBehaviour
    {
        private const float NavMeshSearchRadius = 1f;
        private const float WaveCount = 3f;
        private const float WaveAngle = 22f;

        private static readonly int SpeedParameter = Animator.StringToHash("Speed");
        private static readonly int PoseParameter = Animator.StringToHash("Pose");
        private static readonly int CarryingParameter = Animator.StringToHash("Carrying");
        private static readonly int CoveringEyesParameter = Animator.StringToHash("CoveringEyes");
        private static readonly int LookingDownParameter = Animator.StringToHash("LookingDown");

        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private Animator _animator;
        [SerializeField] private Collider _collider;
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит предмет, который дочка держит в руках.")] private Transform _handPoint;
        [SerializeField, Tooltip("Здесь висит звёздочка, когда дочка — цель задачи.")] private Transform _markerPoint;
        [SerializeField, Min(0.01f)] private float _speedDampTime = 0.1f;
        [SerializeField, Min(0.01f)] private float _turnDuration = 0.25f;

        [Header("Двери на пути")]
        [SerializeField, Min(0f)] private float _doorCheckDistance = 1.2f;
        [SerializeField, Min(0f)] private float _doorCheckHeight = 0.6f;

        private CancellationTokenSource _movement;
        private float _speed;

        public InteractionPoint Interaction => _interaction;
        public Transform HandPoint => _handPoint;
        public Transform MarkerPoint => _markerPoint;

        private void Awake()
        {
            // Дочка появляется в укрытии, вне навигации.
            _agent.enabled = false;
        }

        private void Update()
        {
            _animator.SetFloat(SpeedParameter, _speed, _speedDampTime, Time.deltaTime);
        }

        private void OnDestroy()
        {
            StopMovement();
        }

        public void Place(Transform point)
        {
            StopMovement();
            transform.SetPositionAndRotation(point.position, point.rotation);
            SetPose(DaughterPose.Standing);
        }

        public void SetPose(DaughterPose pose)
        {
            _animator.SetInteger(PoseParameter, (int)pose);
        }

        /// <summary>Прерывает движение и падает на месте. Встаёт, когда поза снова Standing.</summary>
        public void Fall()
        {
            StopMovement();
            SetPose(DaughterPose.Fallen);
        }

        public void SetCarrying(bool isCarrying)
        {
            _animator.SetBool(CarryingParameter, isCarrying);
        }

        public void SetCoveringEyes(bool isCovering)
        {
            _animator.SetBool(CoveringEyesParameter, isCovering);
        }

        public void SetLookingDown(bool isLookingDown)
        {
            _animator.SetBool(LookingDownParameter, isLookingDown);
        }

        /// <summary>Бежит по навигации и открывает двери на пути. Новое движение отменяет предыдущее.</summary>
        public async UniTask RunToAsync(Vector3 destination, CancellationToken cancellationToken)
        {
            CancellationToken movementToken = StartMovement(cancellationToken);

            SetPose(DaughterPose.Standing);

            EnterNavMesh();
            _agent.SetDestination(destination);

            while (_agent.pathPending || _agent.remainingDistance > _agent.stoppingDistance)
            {
                _speed = _agent.velocity.magnitude;
                OpenDoorAhead();
                await UniTask.NextFrame(movementToken);
            }

            StopMovement();
        }

        /// <summary>Идёт рядом с мамой, пока движение не отменят. Когда мама стоит, дочка тоже останавливается.</summary>
        public async UniTask WalkBesideAsync(PlayerCharacter mom, float distance, CancellationToken cancellationToken)
        {
            CancellationToken movementToken = StartMovement(cancellationToken);

            SetPose(DaughterPose.Standing);
            EnterNavMesh();

            while (true)
            {
                // Пока мама только осматривается, дочка не бегает вокруг неё.
                if (mom.IsWalking)
                {
                    _agent.SetDestination(FindPlaceBeside(mom.transform, distance));
                }

                _speed = _agent.velocity.magnitude;
                await UniTask.NextFrame(movementToken);
            }
        }

        /// <summary>Проходит по прямой вне навигации: выбирается из укрытия или садится на диван.</summary>
        public async UniTask StepToAsync(Vector3 destination, CancellationToken cancellationToken)
        {
            CancellationToken movementToken = StartMovement(cancellationToken);
            Vector3 start = transform.position;

            _speed = _agent.speed;
            await SmoothTransition.RunAsync(Vector3.Distance(start, destination) / _agent.speed,
                progress => transform.position = Vector3.Lerp(start, destination, progress), movementToken);

            StopMovement();
        }

        /// <summary>Выпрямляется в укрытии, где пряталась пригнувшись.</summary>
        public UniTask RiseToAsync(Vector3 position, CancellationToken cancellationToken)
        {
            Vector3 start = transform.position;

            return SmoothTransition.RunAsync(_turnDuration,
                progress => transform.position = Vector3.Lerp(start, position, progress), cancellationToken);
        }

        public UniTask TurnToAsync(Vector3 direction, CancellationToken cancellationToken)
        {
            direction.y = 0f;

            Quaternion start = transform.rotation;
            Quaternion target = Quaternion.LookRotation(direction);

            return SmoothTransition.RunAsync(_turnDuration,
                progress => transform.rotation = Quaternion.Slerp(start, target, progress), cancellationToken);
        }

        /// <summary>Покачивает предметом в руках, будто он сам машет на прощание.</summary>
        public UniTask WaveCarriedAsync(float duration, CancellationToken cancellationToken)
        {
            Quaternion startRotation = _handPoint.localRotation;

            return SmoothTransition.RunAsync(duration, progress =>
            {
                float swing = Mathf.Sin(progress * Mathf.PI) * Mathf.Sin(progress * WaveCount * 2f * Mathf.PI);

                _handPoint.localRotation = startRotation * Quaternion.Euler(0f, 0f, swing * WaveAngle);
            }, cancellationToken);
        }

        private void EnterNavMesh()
        {
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit start, NavMeshSearchRadius, NavMesh.AllAreas))
            {
                transform.position = start.position;
            }

            _agent.enabled = true;
        }

        // Сначала сторона, с которой дочка уже идёт, затем другая. В узком месте дочка идёт позади.
        private Vector3 FindPlaceBeside(Transform mom, float distance)
        {
            bool isOnRight = Vector3.Dot(transform.position - mom.position, mom.right) >= 0f;
            Vector3 side = isOnRight ? mom.right : -mom.right;

            if (IsPathFree(mom.position, mom.position + side * distance))
            {
                return mom.position + side * distance;
            }

            if (IsPathFree(mom.position, mom.position - side * distance))
            {
                return mom.position - side * distance;
            }

            return mom.position - mom.forward * distance;
        }

        private static bool IsPathFree(Vector3 from, Vector3 to)
        {
            return NavMesh.SamplePosition(from, out NavMeshHit start, NavMeshSearchRadius, NavMesh.AllAreas)
                && !NavMesh.Raycast(start.position, to, out _, NavMesh.AllAreas);
        }

        private CancellationToken StartMovement(CancellationToken cancellationToken)
        {
            StopMovement();

            _movement = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, destroyCancellationToken);

            // На бегу дочка не толкает маму и не застревает в ней.
            _collider.isTrigger = true;

            return _movement.Token;
        }

        private void StopMovement()
        {
            _movement?.Cancel();
            _movement?.Dispose();
            _movement = null;

            _speed = 0f;
            _agent.enabled = false;
            _collider.isTrigger = false;
        }

        private void OpenDoorAhead()
        {
            Vector3 origin = transform.position + Vector3.up * _doorCheckHeight;

            if (Physics.Raycast(origin, _agent.desiredVelocity, out RaycastHit hit, _doorCheckDistance)
                && hit.collider.GetComponentInParent<Door>() is { } door)
            {
                door.Open();
            }
        }
    }
}
