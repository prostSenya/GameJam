using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Dialogues
{
    public class DialogueService : IDialogueService
    {
        private readonly IGameHud _hud;
        private readonly IAudioService _audioService;
        private readonly IStaticDataService _staticData;
        private readonly IPlayerProvider _playerProvider;

        public bool IsPlaying { get; private set; }

        public DialogueService(IGameHud hud, IAudioService audioService, IStaticDataService staticData,
            IPlayerProvider playerProvider)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
        }

        public UniTask WaitForSilenceAsync(CancellationToken cancellationToken)
        {
            return UniTask.WaitWhile(() => IsPlaying, cancellationToken: cancellationToken);
        }

        public UniTask PlayAsync(DialogueAsset dialogue, CancellationToken cancellationToken)
        {
            return PlayAsync(dialogue, null, cancellationToken);
        }

        public UniTask PlayFromAsync(DialogueAsset dialogue, Vector3 voicePosition, CancellationToken cancellationToken)
        {
            return PlayAsync(dialogue, voicePosition, cancellationToken);
        }

        private async UniTask PlayAsync(DialogueAsset dialogue, Vector3? voicePosition, CancellationToken cancellationToken)
        {
            if (IsPlaying)
            {
                throw new InvalidOperationException($"Диалог {dialogue.name} запущен, пока идёт другой.");
            }

            IsPlaying = true;
            SetControl(dialogue, false);

            try
            {
                foreach (DialogueLine line in dialogue.Lines)
                {
                    await PlayLineAsync(line, voicePosition, cancellationToken);
                }
            }
            finally
            {
                IsPlaying = false;
                _hud.HideSubtitle();
                SetControl(dialogue, true);
            }
        }

        private async UniTask PlayLineAsync(DialogueLine line, Vector3? voicePosition, CancellationToken cancellationToken)
        {
            DialogueConfig config = _staticData.Dialogue;

            _hud.ShowSubtitle(config.GetSpeakerName(line.Speaker), line.Text);

            if (line.Voice != null)
            {
                PlayVoice(line.Voice, voicePosition);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(config.GetDuration(line)), cancellationToken: cancellationToken);
            _hud.HideSubtitle();
            await UniTask.Delay(TimeSpan.FromSeconds(config.PauseBetweenLines), cancellationToken: cancellationToken);
        }

        private void PlayVoice(AudioAsset voice, Vector3? position)
        {
            if (position.HasValue)
            {
                _audioService.PlayOneShotAt(voice, position.Value, _staticData.Dialogue.VoiceDistance);
            }
            else
            {
                _audioService.PlayOneShot(voice);
            }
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
