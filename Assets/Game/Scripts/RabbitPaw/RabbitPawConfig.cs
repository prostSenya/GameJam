using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    [CreateAssetMenu(fileName = "RabbitPawConfig", menuName = "Game/Static Data/Rabbit Paw Config", order = 12)]
    public class RabbitPawConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;

        [Header("Разговор у стола")]
        [SerializeField, Tooltip("Слышно из прихожей.")] private DialogueAsset _tornPawDialogue;
        [SerializeField] private DialogueAsset _thinkDialogue;
        [SerializeField] private DialogueAsset _comfortDialogue;
        [SerializeField] private DialogueAsset _comfortAnswerDialogue;
        [SerializeField] private DialogueAsset _jokeDialogue;
        [SerializeField] private DialogueAsset _jokeAnswerDialogue;

        [Header("Шитьё и два шрама")]
        [SerializeField] private DialogueAsset _askThreadDialogue;
        [SerializeField] private DialogueAsset _threadChosenDialogue;
        [SerializeField] private DialogueAsset _scarsDialogue;
        [SerializeField, Min(0f), Tooltip("Пауза перед репликами про шрамы. Игрок успевает увидеть шов и запястье.")] private float _scarsPause = 1f;
        [SerializeField, Min(0.01f), Tooltip("Сколько заяц летит со стола в руки дочки, секунды.")] private float _takeRabbitDuration = 0.6f;

        [Header("Действия")]
        [SerializeField, Tooltip("Действие по E и первый вариант после «Задуматься».")] private string _comfortAction;
        [SerializeField] private string _jokeAction;

        [Header("Задачи")]
        [SerializeField] private string _approachTask;
        [SerializeField] private string _chooseThreadTask;
        [SerializeField] private string _sewTask;

        [Header("Пояснение перед первым стежком")]
        [SerializeField, TextArea] private string _sewExplanation;

        public string ChapterTitle => _chapterTitle;
        public DialogueAsset TornPawDialogue => _tornPawDialogue;
        public DialogueAsset ThinkDialogue => _thinkDialogue;
        public DialogueAsset ComfortDialogue => _comfortDialogue;
        public DialogueAsset ComfortAnswerDialogue => _comfortAnswerDialogue;
        public DialogueAsset JokeDialogue => _jokeDialogue;
        public DialogueAsset JokeAnswerDialogue => _jokeAnswerDialogue;
        public DialogueAsset AskThreadDialogue => _askThreadDialogue;
        public DialogueAsset ThreadChosenDialogue => _threadChosenDialogue;
        public DialogueAsset ScarsDialogue => _scarsDialogue;
        public float ScarsPause => _scarsPause;
        public float TakeRabbitDuration => _takeRabbitDuration;
        public string ComfortAction => _comfortAction;
        public string JokeAction => _jokeAction;
        public string ApproachTask => _approachTask;
        public string ChooseThreadTask => _chooseThreadTask;
        public string SewTask => _sewTask;
        public string SewExplanation => _sewExplanation;
    }
}
