using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Finale
{
    [CreateAssetMenu(fileName = "FinaleConfig", menuName = "Game/Static Data/Finale Config", order = 14)]
    public class FinaleConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;
        [SerializeField, Min(0f)] private float _fadeInDuration = 3f;

        [Header("Поиск")]
        [SerializeField, Tooltip("Мама зовёт дочку из прихожей.")] private DialogueAsset _arrivalDialogue;
        [SerializeField, Tooltip("Мама заметила незнакомых людей.")] private DialogueAsset _strangersDialogue;
        [SerializeField, Tooltip("Мама спрашивает людей у детской. Они не отвечают.")] private DialogueAsset _whereIsSheDialogue;

        [Header("У кровати")]
        [SerializeField, Min(0f), Tooltip("Сколько игрок смотрит на шов и шрам, секунды.")] private float _seamDuration = 3.5f;
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд мама протягивает шоколадку.")] private float _reachDuration = 2.5f;
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд тепло расходится по комнате.")] private float _warmDuration = 6f;
        [SerializeField, Tooltip("Последняя фраза.")] private DialogueAsset _lastDialogue;
        [SerializeField, Min(0f), Tooltip("Пауза перед затемнением, секунды.")] private float _lastPause = 1f;
        [SerializeField, Min(0f)] private float _fadeOutDuration = 3f;

        [Header("Титры")]
        [SerializeField, TextArea, Tooltip("Надписи появляются на чёрном экране по очереди.")] private string[] _credits = new string[0];
        [SerializeField, Min(0f), Tooltip("Сколько видна каждая надпись, секунды.")] private float _creditDuration = 6f;

        public string ChapterTitle => _chapterTitle;
        public float FadeInDuration => _fadeInDuration;
        public DialogueAsset ArrivalDialogue => _arrivalDialogue;
        public DialogueAsset StrangersDialogue => _strangersDialogue;
        public DialogueAsset WhereIsSheDialogue => _whereIsSheDialogue;
        public float SeamDuration => _seamDuration;
        public float ReachDuration => _reachDuration;
        public float WarmDuration => _warmDuration;
        public DialogueAsset LastDialogue => _lastDialogue;
        public float LastPause => _lastPause;
        public float FadeOutDuration => _fadeOutDuration;
        public string[] Credits => _credits;
        public float CreditDuration => _creditDuration;
    }
}
