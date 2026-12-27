using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Dialogues;
using Game.Scripts.Player;

namespace Game.Scripts.Choices
{
    public class ThinkingService : IThinkingService
    {
        private readonly IDialogueService _dialogueService;
        private readonly IChoiceMenu _choiceMenu;
        private readonly IPlayerProvider _playerProvider;

        public ThinkingService(IDialogueService dialogueService, IChoiceMenu choiceMenu, IPlayerProvider playerProvider)
        {
            _dialogueService = dialogueService ?? throw new ArgumentNullException(nameof(dialogueService));
            _choiceMenu = choiceMenu ?? throw new ArgumentNullException(nameof(choiceMenu));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
        }

        public async UniTask<ChoiceOption> ThinkAsync(DialogueAsset thought, string first, string second,
            CancellationToken cancellationToken)
        {
            await _dialogueService.PlayAsync(thought, cancellationToken);

            PlayerCharacter player = _playerProvider.Player;

            player.SetControlEnabled(false);
            player.SetLookEnabled(false);
            player.SetCursor(PlayerCursor.Dot);

            ChoiceOption choice = await _choiceMenu.ShowAsync(first, second, cancellationToken);

            player.SetCursor(PlayerCursor.Locked);
            player.SetLookEnabled(true);
            player.SetControlEnabled(true);

            return choice;
        }
    }
}
