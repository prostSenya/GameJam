using Game.Scripts.Audio;
using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    [CreateAssetMenu(fileName = "HideAndSeekConfig", menuName = "Game/Static Data/Hide And Seek Config", order = 3)]
    public class HideAndSeekConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;
        [SerializeField] private string _findTask;

        [Header("Считалочка")]
        [SerializeField, Tooltip("Мама считает с закрытыми глазами.")] private DialogueAsset _countDialogue;
        [SerializeField, Tooltip("На этой реплике возвращается изображение.")] private DialogueAsset _startDialogue;
        [SerializeField, Min(0f), Tooltip("Возвращение изображения, секунды.")] private float _openEyesDuration = 0.8f;
        [SerializeField, Tooltip("Дочка убегает по коридору. Пока не указан, шагов нет.")] private AudioAsset _runSteps;

        [Header("Пустое укрытие")]
        [SerializeField, Tooltip("Мама заглянула и никого не нашла.")] private DialogueAsset _emptyDialogue;

        [Header("Находка")]
        [SerializeField] private DialogueAsset _foundDialogue;

        [Header("Задуматься у укрытия")]
        [SerializeField] private DialogueAsset _thinkDialogue;
        [SerializeField] private DialogueAsset _playAlongDialogue;
        [SerializeField] private string _lookChoice;
        [SerializeField] private string _playAlongChoice;

        [Header("Смех из укрытия")]
        [SerializeField, Tooltip("Пока не указан, смеха нет.")] private AudioAsset _laugh;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния смех не слышен, метры.")] private float _laughDistance = 4f;
        [SerializeField, Min(0.1f), Tooltip("От начала одного смешка до начала следующего, секунды.")] private float _laughInterval = 6f;
        [SerializeField, Min(0f), Tooltip("Дочка молчит, если мама остановилась ближе этого расстояния, метры.")] private float _quietDistance = 2f;

        [Header("Ответ на «Подыграть»")]
        [SerializeField, Tooltip("Тихий выдох и смешок. Пока не указан, ответа нет.")] private AudioAsset _trickLaugh;
        [SerializeField, Min(1), Tooltip("Сколько шагов от укрытия должна сделать мама.")] private int _trickStepCount = 2;
        [SerializeField, Min(0.1f), Tooltip("Длина одного шага мамы, метры.")] private float _stepLength = 0.7f;

        public string ChapterTitle => _chapterTitle;
        public string FindTask => _findTask;
        public DialogueAsset CountDialogue => _countDialogue;
        public DialogueAsset StartDialogue => _startDialogue;
        public float OpenEyesDuration => _openEyesDuration;
        public AudioAsset RunSteps => _runSteps;
        public DialogueAsset EmptyDialogue => _emptyDialogue;
        public DialogueAsset FoundDialogue => _foundDialogue;
        public DialogueAsset ThinkDialogue => _thinkDialogue;
        public DialogueAsset PlayAlongDialogue => _playAlongDialogue;
        public string LookChoice => _lookChoice;
        public string PlayAlongChoice => _playAlongChoice;
        public AudioAsset Laugh => _laugh;
        public float LaughDistance => _laughDistance;
        public float LaughInterval => _laughInterval;
        public float QuietDistance => _quietDistance;
        public AudioAsset TrickLaugh => _trickLaugh;
        public int TrickStepCount => _trickStepCount;
        public float StepLength => _stepLength;
    }
}
