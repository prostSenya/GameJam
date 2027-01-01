using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.AppleCutting;
using Game.Scripts.Audio;
using Game.Scripts.Common;
using Game.Scripts.Highlighting;
using UnityEngine;
using VContainer;

namespace Game.Scripts.RabbitPaw
{
    // Выбор ниток и шитьё на столе. Правила движения по пунктиру те же, что при нарезке яблока.
    public class PawSewing : MonoBehaviour
    {
        [SerializeField] private ScenePointer _pointer;
        [SerializeField] private TornRabbit _rabbit;
        [SerializeField] private ThreadSpool[] _spools = new ThreadSpool[0];

        [Header("Стежки")]
        [SerializeField, Tooltip("В том же порядке, что и стежки у зайца.")] private StitchLine[] _lines = new StitchLine[0];
        [SerializeField, Min(0f), Tooltip("На каком расстоянии от края пунктира можно начать стежок.")] private float _startZone = 0.01f;
        [SerializeField, Min(0f), Tooltip("Допустимое отклонение от пунктира.")] private float _tolerance = 0.007f;
        [SerializeField, Min(0.01f)] private float _pullDuration = 0.35f;

        [Header("Игла")]
        [SerializeField, Tooltip("Остриё в начале координат.")] private Transform _needle;
        [SerializeField] private Renderer _needleThread;
        [SerializeField, Min(0f), Tooltip("На столько поднимается игла, пока кнопка мыши отпущена.")] private float _needleRaisedHeight = 0.015f;

        [Header("Звук")]
        [SerializeField, Tooltip("Стежок закончен. Пока не указан, шитьё беззвучное.")] private AudioAsset _stitchSound;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния звука не слышно, метры.")] private float _soundDistance = 6f;

        private IAudioService _audioService;

        /// <summary>Игрок уже хоть раз правильно начал стежок.</summary>
        public bool HasStartedSewing { get; private set; }

        [Inject]
        public void Construct(IAudioService audioService)
        {
            _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
        }

        private void Awake()
        {
            _needle.gameObject.SetActive(false);

            foreach (StitchLine line in _lines)
            {
                line.gameObject.SetActive(false);
            }
        }

        public async UniTask<ThreadSpool> ChooseThreadAsync(Camera view, CancellationToken cancellationToken)
        {
            ThreadSpool chosenSpool = null;

            while (chosenSpool == null)
            {
                await UniTask.NextFrame(cancellationToken);

                foreach (ThreadSpool spool in _spools)
                {
                    bool isPointed = _pointer.IsPointedAt(spool.ClickArea, view);

                    spool.Highlight.SetState(isPointed ? HighlightState.Aimed : HighlightState.Nearby);

                    if (isPointed && _pointer.IsClicked(spool.ClickArea, view))
                    {
                        chosenSpool = spool;
                    }
                }
            }

            foreach (ThreadSpool spool in _spools)
            {
                spool.Highlight.SetState(HighlightState.None);
            }

            return chosenSpool;
        }

        public async UniTask SewAsync(Material thread, Camera view, CancellationToken cancellationToken)
        {
            _rabbit.SetThread(thread);
            _needleThread.sharedMaterial = thread;
            _needle.gameObject.SetActive(true);

            for (int i = 0; i < _lines.Length; i++)
            {
                StitchLine line = _lines[i];
                PawStitch stitch = _rabbit.Stitches[i];
                int linesLeft = _lines.Length - i;

                line.gameObject.SetActive(true);
                await WaitForStitchAsync(line, stitch, view, cancellationToken);
                line.gameObject.SetActive(false);

                stitch.Fasten();
                PlayStitchSound();
                await _rabbit.PullPawAsync((linesLeft - 1f) / linesLeft, i + 1, _pullDuration, cancellationToken);
            }

            _needle.gameObject.SetActive(false);
        }

        private async UniTask WaitForStitchAsync(StitchLine line, PawStitch stitch, Camera view,
            CancellationToken cancellationToken)
        {
            var stroke = new CutStroke(line.HalfLength, _startZone, _tolerance);

            line.Line.Show(stroke);

            while (stroke.State != CutStrokeState.Completed)
            {
                await UniTask.NextFrame(cancellationToken);

                MoveNeedle(line.transform, stroke, view);
                HasStartedSewing |= stroke.State is CutStrokeState.Cutting or CutStrokeState.Completed;
                line.Line.Show(stroke);
                ShowThread(line.transform, stroke, stitch);
            }
        }

        private void MoveNeedle(Transform line, CutStroke stroke, Camera view)
        {
            if (!_pointer.TryGetPoint(new Plane(line.up, line.position), view, out Vector3 point))
            {
                return;
            }

            if (_pointer.IsPressed)
            {
                Vector3 localPoint = line.InverseTransformPoint(point);

                _needle.position = point;
                stroke.Move(new Vector2(localPoint.x, localPoint.z));
            }
            else
            {
                _needle.position = point + line.up * _needleRaisedHeight;
                stroke.Release();
            }
        }

        private static void ShowThread(Transform line, CutStroke stroke, PawStitch stitch)
        {
            if (stroke.State == CutStrokeState.Cutting)
            {
                Vector3 reachedPoint = line.TransformPoint(Vector3.forward * stroke.ReachedPosition);

                stitch.StretchTo(reachedPoint, stroke.IsFromPositiveEnd);
            }
            else
            {
                stitch.Hide();
            }
        }

        private void PlayStitchSound()
        {
            if (_stitchSound != null)
            {
                _audioService.PlayOneShotAt(_stitchSound, transform.position, _soundDistance);
            }
        }
    }
}
