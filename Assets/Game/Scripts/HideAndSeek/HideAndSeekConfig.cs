using Game.Scripts.Audio;
using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    [CreateAssetMenu(fileName = "HideAndSeekConfig", menuName = "Game/Static Data/Hide And Seek Config", order = 3)]
    public class HideAndSeekConfig : ScriptableObject
    {
        [SerializeField] private string _findTaskTitle;
        [SerializeField] private string _findTask;
        [SerializeField] private DialogueAsset _startDialogue;
        [SerializeField] private DialogueAsset _foundDialogue;

        [Header("Смех из укрытия")]
        [SerializeField, Tooltip("Пока не указан, смеха нет.")] private AudioAsset _laugh;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния смех не слышен, метры.")] private float _laughDistance = 4f;
        [SerializeField, Min(0.1f), Tooltip("От начала одного смешка до начала следующего, секунды.")] private float _laughInterval = 6f;

        public string FindTaskTitle => _findTaskTitle;
        public string FindTask => _findTask;
        public DialogueAsset StartDialogue => _startDialogue;
        public DialogueAsset FoundDialogue => _foundDialogue;
        public AudioAsset Laugh => _laugh;
        public float LaughDistance => _laughDistance;
        public float LaughInterval => _laughInterval;
    }
}
