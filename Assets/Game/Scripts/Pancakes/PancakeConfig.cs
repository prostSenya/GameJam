using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Pancakes
{
    [CreateAssetMenu(fileName = "PancakeConfig", menuName = "Game/Static Data/Pancake Config", order = 6)]
    public class PancakeConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;

        [Header("Правила")]
        [SerializeField, Min(1), Tooltip("Сколько кругов сделать венчиком.")] private int _stirTurns = 3;
        [SerializeField, Min(1), Tooltip("Сколько удачных блинов пожарить. Первый, комом, не считается.")] private int _goodPancakes = 3;

        [Header("Время на одной стороне, секунды")]
        [SerializeField, Min(0f), Tooltip("Блин можно переворачивать.")] private float _readyTime = 3f;
        [SerializeField, Min(0f), Tooltip("Край темнеет, первое предупреждение.")] private float _darkeningTime = 5f;
        [SerializeField, Min(0f), Tooltip("Появляется дым, второе предупреждение.")] private float _smokingTime = 7f;
        [SerializeField, Min(0f), Tooltip("Блин подгорел.")] private float _burntTime = 9f;
        [SerializeField, Min(0f), Tooltip("Мама сама убирает подгоревший блин.")] private float _discardTime = 10f;
        [SerializeField, Min(0f), Tooltip("После первого испорченного блина мама сама переворачивает или снимает следующие.")] private float _rescueTime = 8f;

        [Header("Диалоги")]
        [SerializeField] private DialogueAsset _firstPancakeDialogue;
        [SerializeField, Tooltip("Звучит из гостиной.")] private DialogueAsset _firstPancakeAnswer;
        [SerializeField] private DialogueAsset _tooEarlyHint;
        [SerializeField] private DialogueAsset _darkeningHint;
        [SerializeField] private DialogueAsset _smokingHint;

        [Header("Задачи")]
        [SerializeField] private string _mixTask;
        [SerializeField] private string _fryTask;
        [SerializeField] private string _noteTask;
        [SerializeField] private string _orderTask;

        [Header("Пояснения")]
        [SerializeField, TextArea] private string _ingredientsExplanation;
        [SerializeField, TextArea] private string _stirExplanation;
        [SerializeField, TextArea] private string _pourExplanation;
        [SerializeField, TextArea] private string _flipExplanation;

        [Header("Подсказки")]
        [SerializeField] private string _mixPrompt;
        [SerializeField] private string _fryPrompt;
        [SerializeField] private string _readNotePrompt;
        [SerializeField] private string _putNotePrompt;

        public string ChapterTitle => _chapterTitle;
        public int StirTurns => _stirTurns;
        public int GoodPancakes => _goodPancakes;
        public float ReadyTime => _readyTime;
        public float BurntTime => _burntTime;
        public float DiscardTime => _discardTime;
        public float RescueTime => _rescueTime;
        public DialogueAsset FirstPancakeDialogue => _firstPancakeDialogue;
        public DialogueAsset FirstPancakeAnswer => _firstPancakeAnswer;
        public DialogueAsset TooEarlyHint => _tooEarlyHint;
        public DialogueAsset DarkeningHint => _darkeningHint;
        public DialogueAsset SmokingHint => _smokingHint;
        public string MixTask => _mixTask;
        public string FryTask => _fryTask;
        public string NoteTask => _noteTask;
        public string OrderTask => _orderTask;
        public string IngredientsExplanation => _ingredientsExplanation;
        public string StirExplanation => _stirExplanation;
        public string PourExplanation => _pourExplanation;
        public string FlipExplanation => _flipExplanation;
        public string MixPrompt => _mixPrompt;
        public string FryPrompt => _fryPrompt;
        public string ReadNotePrompt => _readNotePrompt;
        public string PutNotePrompt => _putNotePrompt;

        public FryingStage GetStage(float time)
        {
            if (time < _readyTime)
            {
                return FryingStage.Raw;
            }

            if (time < _darkeningTime)
            {
                return FryingStage.Ready;
            }

            if (time < _smokingTime)
            {
                return FryingStage.Darkening;
            }

            return time < _burntTime ? FryingStage.Smoking : FryingStage.Burnt;
        }
    }
}
