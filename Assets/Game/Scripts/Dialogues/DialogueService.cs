using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.UI;

namespace Game.Scripts.Dialogues
{
    public class DialogueService : IDialogueService
    {
        private readonly IGameHud _hud;
        private readonly IAudioService _audioService;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;

        private bool _isPlaying;

        public DialogueService(IGameHud hud, IAudioService audioService, IStaticDataService staticData,
            IPlayerProvider playerProvider)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
        }

        public async UniTask PlayAsync(DialogueAsset dialogue, CancellationToken cancellationToken)
        {
            if (_isPlaying)
            {
                throw new InvalidOperationException($"Диалог {dialogue.name} запущен, пока идёт другой.");
            }

            _isPlaying = true;
            SetControl(dialogue, false);

            try
            {
                foreach (DialogueLine line in dialogue.Lines)
                {
                    await PlayLineAsync(line, cancellationToken);
                }
            }
            finally
            {
                _isPlaying = false;
                _hud.HideSubtitle();
                SetControl(dialogue, true);
            }
        }

        private async UniTask PlayLineAsync(DialogueLine line, CancellationToken cancellationToken)
        {
            DialogueConfig config = _staticData.Dialogue;

            _hud.ShowSubtitle(config.GetSpeakerName(line.Speaker), line.Text);

            if (line.Voice != null)
            {
                _audioService.PlayOneShot(line.Voice);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(config.GetDuration(line)), cancellationToken: cancellationToken);
            _hud.HideSubtitle();
            await UniTask.Delay(TimeSpan.FromSeconds(config.PauseBetweenLines), cancellationToken: cancellationToken);
        }

        private void SetControl(DialogueAsset dialogue, bool isEnabled)
        {
            // Диалог может прерваться из-за выгрузки сцены, тогда мамы уже нет.
            if (dialogue.BlocksMovement && _playerProvider.Player != null)
            {
                _playerProvider.Player.SetControlEnabled(isEnabled);
            }
        }
    }
}
