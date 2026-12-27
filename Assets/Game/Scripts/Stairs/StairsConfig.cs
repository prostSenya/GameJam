using Game.Scripts.Audio;
using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Stairs
{
    [CreateAssetMenu(fileName = "StairsConfig", menuName = "Game/Static Data/Stairs Config", order = 8)]
    public class StairsConfig : ScriptableObject
    {
        [Header("Падение, секунды")]
        [SerializeField, Min(0f), Tooltip("Через сколько после начала падения останавливается время.")] private float _freezeDelay = 0.45f;
        [SerializeField, Min(0f), Tooltip("Сколько дочка падает и лежит после нажатия, прежде чем начнёт вставать.")] private float _standUpDelay = 0.9f;
        [SerializeField, Min(0f), Tooltip("Сколько длится вставание.")] private float _standUpDuration = 1.2f;

        [Header("Камера")]
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд мама поворачивается к дочке. Не дольше, чем до остановки времени.")] private float _lookDuration = 0.4f;
        [SerializeField, Min(0f), Tooltip("Высота точки взгляда над ногами дочки.")] private float _lookHeight = 0.4f;

        [Header("QTE, секунды")]
        [SerializeField, Min(0f), Tooltip("Время на чтение пояснения до появления кнопки.")] private float _buttonDelay = 1.5f;
        [SerializeField, Min(0.1f), Tooltip("За сколько кольцо сужается до точки.")] private float _buttonDuration = 2f;

        [Header("Тексты")]
        [SerializeField, TextArea] private string _explanation;
        [SerializeField] private DialogueAsset _caughtDialogue;

        [Header("Сумерки: скользит мама")]
        [SerializeField] private string _holdHint;
        [SerializeField, Min(0.1f), Tooltip("Сколько секунд есть на пробел.")] private float _holdDuration = 1.2f;
        [SerializeField, Tooltip("Наклон камеры вбок, пока мама теряет равновесие, градусы.")] private float _slipRoll = 8f;
        [SerializeField, Min(0f), Tooltip("На сколько при этом опускается камера, метры.")] private float _slipDrop = 0.06f;
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд мама выпрямляется.")] private float _recoverDuration = 0.5f;

        [Header("Не успели: мама хватается за перила, пакет ударяется о ступеньку")]
        [SerializeField, Tooltip("Наклон камеры вбок, градусы.")] private float _grabRoll = 15f;
        [SerializeField, Min(0f), Tooltip("На сколько опускается камера, метры.")] private float _grabDrop = 0.25f;
        [SerializeField, Min(0.01f), Tooltip("За сколько секунд камера опускается.")] private float _grabDuration = 0.25f;
        [SerializeField, Min(0f), Tooltip("На сколько пакет опускается к ступеньке, метры.")] private float _bagDrop = 0.2f;
        [SerializeField, Tooltip("Пока не указан, пакет ударяется молча.")] private AudioAsset _bagHitSound;

        [Header("После обоих вариантов")]
        [SerializeField] private DialogueAsset _slipDialogue;

        public float FreezeDelay => _freezeDelay;
        public float StandUpDelay => _standUpDelay;
        public float StandUpDuration => _standUpDuration;
        public float LookDuration => _lookDuration;
        public float LookHeight => _lookHeight;
        public float ButtonDelay => _buttonDelay;
        public float ButtonDuration => _buttonDuration;
        public string Explanation => _explanation;
        public DialogueAsset CaughtDialogue => _caughtDialogue;
        public string HoldHint => _holdHint;
        public float HoldDuration => _holdDuration;
        public float SlipRoll => _slipRoll;
        public float SlipDrop => _slipDrop;
        public float RecoverDuration => _recoverDuration;
        public float GrabRoll => _grabRoll;
        public float GrabDrop => _grabDrop;
        public float GrabDuration => _grabDuration;
        public float BagDrop => _bagDrop;
        public AudioAsset BagHitSound => _bagHitSound;
        public DialogueAsset SlipDialogue => _slipDialogue;
    }
}
