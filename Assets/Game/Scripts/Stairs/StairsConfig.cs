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

        public float FreezeDelay => _freezeDelay;
        public float StandUpDelay => _standUpDelay;
        public float StandUpDuration => _standUpDuration;
        public float LookDuration => _lookDuration;
        public float LookHeight => _lookHeight;
        public float ButtonDelay => _buttonDelay;
        public float ButtonDuration => _buttonDuration;
        public string Explanation => _explanation;
        public DialogueAsset CaughtDialogue => _caughtDialogue;
    }
}
