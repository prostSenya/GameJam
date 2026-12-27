using Game.Scripts.Dialogues;
using UnityEngine;

namespace Game.Scripts.Shop
{
    [CreateAssetMenu(fileName = "ShopConfig", menuName = "Game/Static Data/Shop Config", order = 9)]
    public class ShopConfig : ScriptableObject
    {
        [SerializeField, Tooltip("Титульник главы в левом верхнем углу.")] private string _chapterTitle;

        [Header("Дорога к магазину")]
        [SerializeField] private string _goToShopTask;
        [SerializeField] private string _enterPrompt;

        [Header("Заказ")]
        [SerializeField] private string _takeOrderTask;
        [SerializeField] private string _takeOrderPrompt;
        [SerializeField, Min(0f), Tooltip("Сколько пакет перемещается с прилавка в руки, секунды.")] private float _takeOrderDuration = 0.6f;
        [SerializeField, Tooltip("Дочка замечает зайца, пока мама поднимает пакет.")] private DialogueAsset _rabbitDialogue;

        public string ChapterTitle => _chapterTitle;
        public string GoToShopTask => _goToShopTask;
        public string EnterPrompt => _enterPrompt;
        public string TakeOrderTask => _takeOrderTask;
        public string TakeOrderPrompt => _takeOrderPrompt;
        public float TakeOrderDuration => _takeOrderDuration;
        public DialogueAsset RabbitDialogue => _rabbitDialogue;
    }
}
