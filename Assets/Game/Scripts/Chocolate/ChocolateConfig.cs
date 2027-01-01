using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Chocolate
{
    [CreateAssetMenu(fileName = "ChocolateConfig", menuName = "Game/Static Data/Chocolate Config", order = 13)]
    public class ChocolateConfig : ScriptableObject
    {
        [Header("Забытая шоколадка")]
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;
        [SerializeField, Tooltip("Дочка спрашивает про начинку, мама вспоминает про шоколад.")] private DialogueAsset _forgottenDialogue;
        [SerializeField] private string _buyTask;

        [Header("Прощание у двери")]
        [SerializeField, Tooltip("Действие по E и первый вариант после «Задуматься».")] private string _goodbyeAction;
        [SerializeField] private string _hugAction;
        [SerializeField] private DialogueAsset _thinkDialogue;
        [SerializeField] private DialogueAsset _goodbyeDialogue;
        [SerializeField] private DialogueAsset _hugDialogue;
        [SerializeField, Tooltip("Дочка отвечает после обеих веток.")] private DialogueAsset _waitDialogue;
        [SerializeField, Min(0.01f), Tooltip("Сколько дочка машет зайцем, секунды.")] private float _waveDuration = 1.6f;
        [SerializeField, Min(0.1f), Tooltip("Между мамой и дочкой во время объятия, метры.")] private float _hugDistance = 0.55f;
        [SerializeField, Min(0f), Tooltip("На сколько мама приседает к дочке, метры.")] private float _hugDrop = 0.35f;
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд мама приседает и встаёт.")] private float _hugMoveDuration = 0.8f;
        [SerializeField, Min(0f), Tooltip("Пауза после объятия, секунды.")] private float _hugPause = 1f;

        [Header("Дорога")]
        [SerializeField] private string _roadChapterTitle;
        [SerializeField, Min(0f)] private float _fadeOutDuration = 0.6f;
        [SerializeField, Min(0f)] private float _fadeInDuration = 1.5f;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния туман скрывает всё, метры. Днём и с мусором он реже.")] private float _fogEndDistance = 45f;
        [SerializeField, Min(0f)] private float _fogStartDistance = 4f;
        [SerializeField, Min(1f), Tooltip("Во сколько раз гуще идёт снег.")] private float _snowMultiplier = 2f;

        [Header("Магазин")]
        [SerializeField] private string _takePrompt;
        [SerializeField, Min(0f), Tooltip("Сколько плитка перемещается с прилавка в руки, секунды.")] private float _takeDuration = 0.6f;

        public string ChapterTitle => _chapterTitle;
        public DialogueAsset ForgottenDialogue => _forgottenDialogue;
        public string BuyTask => _buyTask;
        public string GoodbyeAction => _goodbyeAction;
        public string HugAction => _hugAction;
        public DialogueAsset ThinkDialogue => _thinkDialogue;
        public DialogueAsset GoodbyeDialogue => _goodbyeDialogue;
        public DialogueAsset HugDialogue => _hugDialogue;
        public DialogueAsset WaitDialogue => _waitDialogue;
        public float WaveDuration => _waveDuration;
        public float HugDistance => _hugDistance;
        public float HugDrop => _hugDrop;
        public float HugMoveDuration => _hugMoveDuration;
        public float HugPause => _hugPause;
        public string RoadChapterTitle => _roadChapterTitle;
        public float FadeOutDuration => _fadeOutDuration;
        public float FadeInDuration => _fadeInDuration;
        public float FogEndDistance => _fogEndDistance;
        public float FogStartDistance => _fogStartDistance;
        public float SnowMultiplier => _snowMultiplier;
        public string TakePrompt => _takePrompt;
        public float TakeDuration => _takeDuration;
    }
}
