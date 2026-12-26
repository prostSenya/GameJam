using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Audio;
using Game.Scripts.Daughters;
using Game.Scripts.Dialogues;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Player;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.HideAndSeek
{
    public class HideAndSeekEpisode
    {
        private readonly HideAndSeekStage _stage;
        private readonly Daughter _daughter;
        private readonly IStaticDataService _staticData;
        private readonly IDialogueService _dialogueService;
        private readonly IAudioService _audioService;
        private readonly IPlayerProvider _playerProvider;
        private readonly IGameHud _hud;
        private readonly StoryProgress _storyProgress;

        public HideAndSeekEpisode(HideAndSeekStage stage, Daughter daughter, IStaticDataService staticData,
            IDialogueService dialogueService, IAudioService audioService, IPlayerProvider playerProvider, IGameHud hud,
            StoryProgress storyProgress)
        {
            _stage = stage != null ? stage : throw new ArgumentNullException(nameof(stage));
            _daughter = daughter != null ? daughter : throw new ArgumentNullException(nameof(daughter));
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _dialogueService = dialogueService ?? throw new ArgumentNullException(nameof(dialogueService));
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _playerProvider = playerProvider ?? throw new ArgumentNullException(nameof(playerProvider));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _storyProgress = storyProgress ?? throw new ArgumentNullException(nameof(storyProgress));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            HideAndSeekConfig config = _staticData.HideAndSeek;
            HidingSpot daughterSpot = _stage.Spots[Random.Range(0, _stage.Spots.Count)];

            _daughter.Place(daughterSpot.DaughterPoint, daughterSpot.DaughterPose);

            await _stage.StartZone.WaitForPlayerAsync(cancellationToken);
            await _dialogueService.PlayAsync(config.StartDialogue, cancellationToken);

            _hud.ShowTask(config.FindTask);
            await SearchAsync(daughterSpot, cancellationToken);
            _hud.HideTask();

            _storyProgress.DaughterFoundAt = daughterSpot.Place;

            await MeetAsync(daughterSpot, config, cancellationToken);
        }

        private async UniTask SearchAsync(HidingSpot daughterSpot, CancellationToken cancellationToken)
        {
            using var laughing = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            LaughAsync(daughterSpot, laughing.Token).Forget();

            SetSearchActive(true);

            HidingSpot checkedSpot;

            do
            {
                checkedSpot = await WaitForCheckAsync(cancellationToken);

                if (checkedSpot == daughterSpot)
                {
                    laughing.Cancel();
                }

                PlayerCharacter player = _playerProvider.Player;

                player.SetControlEnabled(false);
                await checkedSpot.RevealAsync(player, cancellationToken);
                player.SetControlEnabled(true);
            }
            while (checkedSpot != daughterSpot);

            SetSearchActive(false);
        }

        private async UniTask<HidingSpot> WaitForCheckAsync(CancellationToken cancellationToken)
        {
            var check = new UniTaskCompletionSource<HidingSpot>();

            void OnChecked(HidingSpot spot)
            {
                check.TrySetResult(spot);
            }

            foreach (HidingSpot spot in _stage.Spots)
            {
                spot.Checked += OnChecked;
            }

            try
            {
                return await check.Task.AttachExternalCancellation(cancellationToken);
            }
            finally
            {
                foreach (HidingSpot spot in _stage.Spots)
                {
                    spot.Checked -= OnChecked;
                }
            }
        }

        private async UniTaskVoid LaughAsync(HidingSpot spot, CancellationToken cancellationToken)
        {
            HideAndSeekConfig config = _staticData.HideAndSeek;

            if (config.Laugh == null)
            {
                return;
            }

            while (true)
            {
                _audioService.PlayOneShotAt(config.Laugh, spot.DaughterPoint.position, config.LaughDistance);
                await UniTask.Delay(TimeSpan.FromSeconds(config.LaughInterval), cancellationToken: cancellationToken);
            }
        }

        private async UniTask MeetAsync(HidingSpot spot, HideAndSeekConfig config, CancellationToken cancellationToken)
        {
            PlayerCharacter player = _playerProvider.Player;

            _daughter.SetPose(DaughterPose.Standing);
            _daughter.TurnToAsync(player.Position - spot.DaughterPoint.position, cancellationToken).Forget();
            await _dialogueService.PlayAsync(config.FoundDialogue, cancellationToken);

            RunToPlayAsync(spot.GetExitPosition(player.Position), cancellationToken).Forget();
        }

        // Следующий эпизод не ждёт, пока дочка добежит, и может позвать её раньше.
        private async UniTaskVoid RunToPlayAsync(Vector3 exitPosition, CancellationToken cancellationToken)
        {
            await _daughter.TurnToAsync(exitPosition - _daughter.transform.position, cancellationToken);
            await _daughter.StepToAsync(exitPosition, cancellationToken);
            await _daughter.RunToAsync(_stage.PlayPoint.position, cancellationToken);

            _daughter.Place(_stage.PlayPoint, DaughterPose.Crouching);
        }

        private void SetSearchActive(bool isActive)
        {
            foreach (HidingSpot spot in _stage.Spots)
            {
                spot.SetSearchActive(isActive);
            }
        }
    }
}
