using Game.Scripts.Audio;
using Game.Scripts.Doors;
using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Tutorial
{
    // Места в сцене, которые нужны вступлению.
    public class TutorialStage : MonoBehaviour
    {
        [SerializeField] private Door _bedroomDoor;
        [SerializeField, Tooltip("Середина двери. Отсюда слышен стук, и сюда игрок должен посмотреть.")] private Transform _knockPoint;
        [SerializeField, Tooltip("Здесь висит звёздочка задачи «Открыть дверь».")] private Transform _doorMarkerPoint;
        [SerializeField, Tooltip("Отсюда слышен голос дочки, пока дверь закрыта.")] private Transform _voicePoint;
        [SerializeField, Tooltip("Дочка стоит на пороге и не выпускает маму в коридор.")] private Transform _daughterPoint;
        [SerializeField] private MovingSound _runSteps;

        [Header("Действия у порога, доступны при любом направлении взгляда")]
        [SerializeField] private ThinkPoint _thinkPoint;
        [SerializeField] private InteractionPoint _closeEyesPoint;

        public Door BedroomDoor => _bedroomDoor;
        public Vector3 KnockPosition => _knockPoint.position;
        public Transform DoorMarkerPoint => _doorMarkerPoint;
        public Vector3 VoicePosition => _voicePoint.position;
        public Transform DaughterPoint => _daughterPoint;
        public MovingSound RunSteps => _runSteps;
        public ThinkPoint ThinkPoint => _thinkPoint;
        public InteractionPoint CloseEyesPoint => _closeEyesPoint;
    }
}
