using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.Story
{
    // Объект лежит в слое Ignore Raycast, чтобы зона не мешала взаимодействию с предметами за ней.
    [RequireComponent(typeof(Collider))]
    public class PlayerZone : MonoBehaviour
    {
        public bool IsPlayerInside { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlayerCharacter _))
            {
                IsPlayerInside = true;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlayerCharacter _))
            {
                IsPlayerInside = false;
            }
        }

        public UniTask WaitForPlayerAsync(CancellationToken cancellationToken)
        {
            return UniTask.WaitUntil(() => IsPlayerInside, cancellationToken: cancellationToken);
        }
    }
}
