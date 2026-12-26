using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    [CreateAssetMenu(fileName = "AppleConfig", menuName = "Game/Static Data/Apple Config", order = 4)]
    public class AppleConfig : ScriptableObject
    {
        [Header("Диалоги")]
        [SerializeField] private DialogueAsset _takeAppleDialogue;
        [SerializeField] private DialogueAsset _giveBowlDialogue;
        [SerializeField, Tooltip("Реплика на бегу, когда дочка уносит миску.")] private DialogueAsset _leaveDialogue;

        [Header("Задачи")]
        [SerializeField] private string _cookTask;
        [SerializeField] private string _takeAppleTask;
        [SerializeField] private string _cutTask;
        [SerializeField] private string _fillBowlTask;
        [SerializeField] private string _giveBowlTask;

        [Header("Подсказки")]
        [SerializeField] private string _takeApplePrompt;
        [SerializeField] private string _giveBowlPrompt;

        public DialogueAsset TakeAppleDialogue => _takeAppleDialogue;
        public DialogueAsset GiveBowlDialogue => _giveBowlDialogue;
        public DialogueAsset LeaveDialogue => _leaveDialogue;
        public string CookTask => _cookTask;
        public string TakeAppleTask => _takeAppleTask;
        public string CutTask => _cutTask;
        public string FillBowlTask => _fillBowlTask;
        public string GiveBowlTask => _giveBowlTask;
        public string TakeApplePrompt => _takeApplePrompt;
        public string GiveBowlPrompt => _giveBowlPrompt;
    }
}
