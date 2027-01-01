using UnityEngine;

namespace Game.Scripts.Player
{
    public class PlayerAnimation : MonoBehaviour
    {
        private static readonly int SpeedParameter = Animator.StringToHash("Speed");

        [SerializeField] private CharacterController _controller;
        [SerializeField] private Animator _animator;
        [SerializeField, Min(0f)] private float _dampTime = 0.1f;

        private void Update()
        {
            Vector3 velocity = _controller.velocity;
            velocity.y = 0f;

            _animator.SetFloat(SpeedParameter, velocity.magnitude, _dampTime, Time.deltaTime);
        }
    }
}
