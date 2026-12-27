using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Evening
{
    [CreateAssetMenu(fileName = "EveningConfig", menuName = "Game/Static Data/Evening Config", order = 11)]
    public class EveningConfig : ScriptableObject
    {
        [Header("Переход из магазина домой, секунды")]
        [SerializeField, Min(0f)] private float _fadeOutDuration = 1.2f;
        [SerializeField, Tooltip("Надпись на чёрном экране.")] private string _caption;
        [SerializeField, Min(0f)] private float _captionDuration = 3.5f;
        [SerializeField, Min(0f)] private float _fadeInDuration = 2f;

        [Header("Мусор")]
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _trashChapterTitle;
        [SerializeField] private string _trashTask;
        [SerializeField] private string _takeTrashPrompt;
        [SerializeField, Min(0f), Tooltip("Сколько мешок поднимается с пола в руки, секунды.")] private float _takeTrashDuration = 0.6f;
        [SerializeField] private DialogueAsset _trashDialogue;
        [SerializeField] private string _throwAwayPrompt;
        [SerializeField, Min(0f), Tooltip("Сколько мешок летит из рук в бак, секунды.")] private float _throwAwayDuration = 0.6f;
        [SerializeField, Min(0f), Tooltip("Высота дуги, по которой летит мешок, метры.")] private float _throwAwayHeight = 0.5f;

        [Header("Возвращение домой")]
        [SerializeField] private string _returnHomeTask;
        [SerializeField] private string _enterHomePrompt;

        public float FadeOutDuration => _fadeOutDuration;
        public string Caption => _caption;
        public float CaptionDuration => _captionDuration;
        public float FadeInDuration => _fadeInDuration;
        public string TrashChapterTitle => _trashChapterTitle;
        public string TrashTask => _trashTask;
        public string TakeTrashPrompt => _takeTrashPrompt;
        public float TakeTrashDuration => _takeTrashDuration;
        public DialogueAsset TrashDialogue => _trashDialogue;
        public string ThrowAwayPrompt => _throwAwayPrompt;
        public float ThrowAwayDuration => _throwAwayDuration;
        public float ThrowAwayHeight => _throwAwayHeight;
        public string ReturnHomeTask => _returnHomeTask;
        public string EnterHomePrompt => _enterHomePrompt;
    }
}
