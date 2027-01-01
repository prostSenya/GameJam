using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Interaction;
using Game.Scripts.Player;
using UnityEngine;

namespace Game.Scripts.Story
{
    // Дверь на улице, за которой начинается другая сцена.
    public class Entrance : MonoBehaviour
    {
        [SerializeField, Tooltip("Пока мама здесь, она может войти.")] private PlayerZone _zone;
        [SerializeField] private InteractionPoint _interaction;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи.")] private Transform _markerPoint;

        public Transform MarkerPoint => _markerPoint;

        /// <summary>Ждёт, пока мама войдёт. Кнопка доступна у двери при любом направлении взгляда.</summary>
        public async UniTask WaitForEnterAsync(PlayerCharacter player, string prompt, CancellationToken cancellationToken)
        {
            UniTask enter = _interaction.WaitAsync(prompt, cancellationToken);

            while (_interaction.CanInteract)
            {
                player.SetFocus(_zone.IsPlayerInside ? _interaction : null);
                await UniTask.NextFrame(cancellationToken);
            }

            await enter;
            player.SetFocus(null);
        }
    }
}
