using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.ClawGame
{
    [CreateAssetMenu(fileName = "ClawGameConfig", menuName = "Game/Static Data/Claw Game Config", order = 10)]
    public class ClawGameConfig : ScriptableObject
    {
        [Header("Правила")]
        [SerializeField, Min(0), Tooltip("После стольких промахов клешня сама наводится на ближайшего зайца.")] private int _missesBeforeHelp = 2;
        [SerializeField, Min(0.1f), Tooltip("За сколько секунд кольцо QTE сужается до точки.")] private float _buttonDuration = 2f;

        [Header("Заяц в руках, секунды")]
        [SerializeField, Min(0f), Tooltip("Сколько заяц летит из лотка в руки.")] private float _takeDuration = 0.6f;
        [SerializeField, Min(0f), Tooltip("Сколько смотреть на снежинки, прежде чем мама заговорит.")] private float _snowDuration = 0.8f;
        [SerializeField, Min(0.01f), Tooltip("За сколько мама поворачивается к дочке, чтобы отдать зайца.")] private float _lookDuration = 0.5f;

        [Header("Тексты")]
        [SerializeField] private string _task;
        [SerializeField] private string _playPrompt;
        [SerializeField, Tooltip("Видна, пока игрок водит клешнёй.")] private string _lowerHint;
        [SerializeField] private string _touchEarPrompt;
        [SerializeField, TextArea] private string _explanation;

        [Header("Диалоги")]
        [SerializeField, Tooltip("Мама берётся за рычаг.")] private DialogueAsset _startDialogue;
        [SerializeField, Tooltip("Дочка просит потрогать уши.")] private DialogueAsset _earsDialogue;
        [SerializeField, Tooltip("Мама предлагает понести зайца.")] private DialogueAsset _softEarsDialogue;
        [SerializeField, Tooltip("Дочка забирает зайца.")] private DialogueAsset _carryDialogue;

        public int MissesBeforeHelp => _missesBeforeHelp;
        public float ButtonDuration => _buttonDuration;
        public float TakeDuration => _takeDuration;
        public float SnowDuration => _snowDuration;
        public float LookDuration => _lookDuration;
        public string Task => _task;
        public string PlayPrompt => _playPrompt;
        public string LowerHint => _lowerHint;
        public string TouchEarPrompt => _touchEarPrompt;
        public string Explanation => _explanation;
        public DialogueAsset StartDialogue => _startDialogue;
        public DialogueAsset EarsDialogue => _earsDialogue;
        public DialogueAsset SoftEarsDialogue => _softEarsDialogue;
        public DialogueAsset CarryDialogue => _carryDialogue;
    }
}
