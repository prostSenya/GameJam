using Game.Scripts.Highlighting;
using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.ClawGame
{
    // Розовый заяц, которого можно достать из автомата.
    public class ClawPrize : MonoBehaviour
    {
        [SerializeField] private Highlight _highlight;
        [SerializeField, Tooltip("Ухо. Доступно, когда заяц уже у мамы в руках.")] private InteractionPoint _ear;
        [SerializeField, Tooltip("За это место зайца берёт клешня.")] private Transform _center;
        [SerializeField, Tooltip("Снежинки, которые вылетают из-под пальцев.")] private ParticleSystem _snow;

        public InteractionPoint Ear => _ear;
        public Transform Center => _center;

        public void SetAimed(bool isAimed)
        {
            _highlight.SetState(isAimed ? HighlightState.Aimed : HighlightState.None);
        }

        public void PlaySnow()
        {
            _snow.Play();
        }
    }
}
