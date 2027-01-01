using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;

namespace Game.Scripts.RabbitPaw
{
    // Заяц с оторванной лапкой. Когда лапка пришита вплотную, выглядит как целый, но со стежками.
    public class TornRabbit : MonoBehaviour
    {
        [SerializeField, Tooltip("В нуле локальных координат лапка стоит вплотную к телу.")] private Transform _paw;
        [SerializeField, Tooltip("В том порядке, в котором их шьют.")] private PawStitch[] _stitches = new PawStitch[0];

        public IReadOnlyList<PawStitch> Stitches => _stitches;

        public void SetThread(Material material)
        {
            foreach (PawStitch stitch in _stitches)
            {
                stitch.SetMaterial(material);
            }
        }

        /// <summary>Лапка давно пришита: стоит вплотную, все стежки на месте.</summary>
        public void ShowSewn(Material thread)
        {
            _paw.localPosition = Vector3.zero;
            SetThread(thread);

            foreach (PawStitch stitch in _stitches)
            {
                stitch.Fasten();
            }
        }

        /// <summary>Затягивает нить: лапка придвигается к телу вместе с готовыми стежками.</summary>
        /// <param name="gap">Какая часть нынешнего разрыва останется.</param>
        /// <param name="fastenedStitches">Сколько стежков уже готово.</param>
        public UniTask PullPawAsync(float gap, int fastenedStitches, float duration, CancellationToken cancellationToken)
        {
            Vector3 startPosition = _paw.localPosition;
            Vector3 targetPosition = startPosition * gap;

            return SmoothTransition.RunAsync(duration, progress =>
            {
                _paw.localPosition = Vector3.Lerp(startPosition, targetPosition, progress);

                for (int i = 0; i < fastenedStitches; i++)
                {
                    _stitches[i].Fasten();
                }
            }, cancellationToken);
        }
    }
}
