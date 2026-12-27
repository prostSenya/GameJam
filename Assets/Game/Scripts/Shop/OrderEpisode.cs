using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.UI;

namespace Game.Scripts.Shop
{
    // Мама забирает пакет у продавщицы. Пока она его поднимает, дочка замечает зайца в автомате.
    public class OrderEpisode
    {
        private readonly ShopCounter _counter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogues;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;

        public OrderEpisode(ShopCounter counter, IStaticDataService staticData, IDialogueService dialogues,
            IPlayerProvider playerProvider, IGameHud hud)
        {
            _counter = counter != null ? counter : throw new ArgumentNullException(nameof(counter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogues = dialogues ?? throw new ArgumentNullException(nameof(dialogues));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            ShopConfig config = _staticData.Shop;

            _hud.ShowTask(config.TakeOrderTask, _counter.MarkerPoint);
            await _counter.Saleswoman.WaitAsync(config.TakeOrderPrompt, cancellationToken);
            _hud.HideTask();

            await UniTask.WhenAll(
                _playerProvider.Player.Hands.TakeAsync(_counter.Order, config.TakeOrderDuration, cancellationToken),
                _dialogues.PlayAsync(config.RabbitDialogue, cancellationToken));
        }
    }
}
