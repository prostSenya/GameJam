using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    [CreateAssetMenu(fileName = "AppleConfig", menuName = "Game/Static Data/Apple Config", order = 4)]
    public class AppleConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;

        [Header("Диалоги")]
        [SerializeField] private DialogueAsset _arriveDialogue;
        [SerializeField] private DialogueAsset _giveBowlDialogue;
        [SerializeField, Tooltip("Реплика на бегу, когда дочка уносит миску.")] private DialogueAsset _leaveDialogue;

        [SerializeField, Min(0f), Tooltip("Пауза после передачи миски. Игрок успевает заметить шрам на запястье дочки, пока его не закрыли субтитры.")] private float _bowlPause = 1f;

        [Header("Задачи")]
        [SerializeField] private string _cookTask;
        [SerializeField] private string _cutTask;
        [SerializeField] private string _fillBowlTask;
        [SerializeField] private string _giveBowlTask;

        [Header("Пояснения при нарезке первого яблока")]
        [SerializeField, TextArea] private string _cutExplanation;
        [SerializeField, TextArea] private string _fillBowlExplanation;

        [Header("Подсказки")]
        [SerializeField] private string _cookPrompt;
        [SerializeField] private string _giveBowlPrompt;

        public string ChapterTitle => _chapterTitle;
        public DialogueAsset ArriveDialogue => _arriveDialogue;
        public DialogueAsset GiveBowlDialogue => _giveBowlDialogue;
        public DialogueAsset LeaveDialogue => _leaveDialogue;
        public float BowlPause => _bowlPause;
        public string CookTask => _cookTask;
        public string CutTask => _cutTask;
        public string FillBowlTask => _fillBowlTask;
        public string GiveBowlTask => _giveBowlTask;
        public string CutExplanation => _cutExplanation;
        public string FillBowlExplanation => _fillBowlExplanation;
        public string CookPrompt => _cookPrompt;
        public string GiveBowlPrompt => _giveBowlPrompt;
    }
}
