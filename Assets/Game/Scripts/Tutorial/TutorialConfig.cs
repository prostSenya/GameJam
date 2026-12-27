using Game.Scripts.Audio;
using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Tutorial
{
    [CreateAssetMenu(fileName = "TutorialConfig", menuName = "Game/Static Data/Tutorial Config", order = 5)]
    public class TutorialConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;

        [Header("Начало")]
        [SerializeField] private string _dateCaption;
        [SerializeField, Min(0f), Tooltip("Появление изображения из чёрного экрана, секунды.")] private float _wakeUpDuration = 2f;
        [SerializeField, Min(0f), Tooltip("Сколько видна дата, секунды.")] private float _dateDuration = 2.5f;
        [SerializeField, Min(0f), Tooltip("Затемнение, когда мама закрывает глаза, секунды.")] private float _closeEyesDuration = 0.8f;

        [Header("Звук. Пока запись не указана, на её месте тишина")]
        [SerializeField, Tooltip("Новогодняя мелодия.")] private AudioAsset _music;
        [SerializeField, Tooltip("Ребёнок пробегает по коридору к двери.")] private AudioAsset _runSteps;
        [SerializeField] private AudioAsset _knock;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния стука не слышно, метры.")] private float _knockDistance = 12f;

        [Header("Задача и подсказки")]
        [SerializeField] private string _openDoorTask;
        [SerializeField] private string _lookHint;
        [SerializeField] private string _moveHint;
        [SerializeField, Min(0f), Tooltip("Пауза между появлением задачи и подсказкой о ходьбе. Игрок успевает прочитать задачу, секунды.")] private float _moveHintDelay = 1.5f;
        [SerializeField] private string _closeEyesPrompt;

        [Header("Стук в дверь")]
        [SerializeField] private DialogueAsset _firstCallDialogue;
        [SerializeField] private DialogueAsset _secondCallDialogue;

        [Header("Первый выбор")]
        [SerializeField] private DialogueAsset _questionDialogue;
        [SerializeField, TextArea, Tooltip("Пояснение к подсказке «Задуматься» на затемнённом экране.")] private string _thinkExplanation;
        [SerializeField] private DialogueAsset _thinkDialogue;
        [SerializeField] private string _seeChoice;
        [SerializeField] private string _playAlongChoice;

        [Header("Ветка «Вижу тебя»")]
        [SerializeField] private DialogueAsset _seeDialogue;
        [SerializeField, Tooltip("Дочка убрала руки и смотрит на ноги.")] private DialogueAsset _forgotDialogue;

        [Header("Ветка «Подыграть»")]
        [SerializeField] private DialogueAsset _playAlongDialogue;
        [SerializeField, Tooltip("Дочка резко убирает ладони.")] private DialogueAsset _booDialogue;
        [SerializeField] private DialogueAsset _scaredDialogue;

        [Header("Приглашение в прятки")]
        [SerializeField] private DialogueAsset _inviteDialogue;

        public string ChapterTitle => _chapterTitle;
        public string DateCaption => _dateCaption;
        public float WakeUpDuration => _wakeUpDuration;
        public float DateDuration => _dateDuration;
        public float CloseEyesDuration => _closeEyesDuration;
        public AudioAsset Music => _music;
        public AudioAsset RunSteps => _runSteps;
        public AudioAsset Knock => _knock;
        public float KnockDistance => _knockDistance;
        public string OpenDoorTask => _openDoorTask;
        public string LookHint => _lookHint;
        public string MoveHint => _moveHint;
        public float MoveHintDelay => _moveHintDelay;
        public string CloseEyesPrompt => _closeEyesPrompt;
        public DialogueAsset FirstCallDialogue => _firstCallDialogue;
        public DialogueAsset SecondCallDialogue => _secondCallDialogue;
        public DialogueAsset QuestionDialogue => _questionDialogue;
        public string ThinkExplanation => _thinkExplanation;
        public DialogueAsset ThinkDialogue => _thinkDialogue;
        public string SeeChoice => _seeChoice;
        public string PlayAlongChoice => _playAlongChoice;
        public DialogueAsset SeeDialogue => _seeDialogue;
        public DialogueAsset ForgotDialogue => _forgotDialogue;
        public DialogueAsset PlayAlongDialogue => _playAlongDialogue;
        public DialogueAsset BooDialogue => _booDialogue;
        public DialogueAsset ScaredDialogue => _scaredDialogue;
        public DialogueAsset InviteDialogue => _inviteDialogue;
    }
}
