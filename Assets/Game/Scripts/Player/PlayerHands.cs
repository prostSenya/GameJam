using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Common;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Scripts.Player
{
    // Предмет, который мама несёт. Его рисует отдельная камера поверх готового кадра, как оружие в шутерах,
    // поэтому рядом с мебелью и стенами он не проваливается в них.
    public class PlayerHands : MonoBehaviour
    {
        private const string HeldItemLayer = "HeldItem";

        [SerializeField, Tooltip("Здесь висит предмет, который мама несёт в руках.")] private Transform _carryPoint;
        [SerializeField, Tooltip("Видит только слой HeldItem и включена, только пока в руках есть предмет.")] private Camera _itemCamera;
        [SerializeField, Tooltip("Основная камера мамы.")] private Camera _viewCamera;

        private readonly Dictionary<GameObject, int> _worldLayers = new();
        private Transform _item;
        private bool _hasPostProcessing;

        private void Awake()
        {
            SetItemVisible(false);
        }

        /// <summary>Постэффекты сцены. Предмет в руках обрабатывается вместе с остальным кадром.</summary>
        public void SetPostProcessing(bool isEnabled)
        {
            _hasPostProcessing = isEnabled;
            UpdatePostProcessing();
        }

        public void Take(Transform item)
        {
            Hold(item);
            ItemMotion.PutInto(item, _carryPoint);
        }

        /// <summary>Плавно поднимает предмет в руки. Мама в это время может идти.</summary>
        public UniTask TakeAsync(Transform item, float duration, CancellationToken cancellationToken)
        {
            Hold(item);
            item.SetParent(_carryPoint, true);

            Vector3 startPosition = item.localPosition;
            Quaternion startRotation = item.localRotation;

            return SmoothTransition.RunAsync(duration, progress => item.SetLocalPositionAndRotation(
                Vector3.Lerp(startPosition, Vector3.zero, progress),
                Quaternion.Slerp(startRotation, Quaternion.identity, progress)), cancellationToken);
        }

        /// <summary>Рывком опускает предмет в руках и возвращает его обратно.</summary>
        public UniTask JerkAsync(float drop, float duration, CancellationToken cancellationToken)
        {
            Transform item = _item;
            Vector3 startPosition = item.localPosition;

            return SmoothTransition.RunAsync(duration,
                progress => item.localPosition = startPosition + Vector3.down * (Mathf.Sin(progress * Mathf.PI) * drop),
                cancellationToken);
        }

        /// <summary>Сразу перекладывает предмет из рук в точку parent.</summary>
        public void PutInto(Transform parent)
        {
            ItemMotion.PutInto(Detach(), parent);
        }

        /// <summary>Отпускает предмет. Он остаётся в воздухе там, где был.</summary>
        public Transform Release()
        {
            Transform item = Detach();
            item.SetParent(null, true);

            return item;
        }

        private Transform Detach()
        {
            Transform item = _item;

            foreach ((GameObject part, int layer) in _worldLayers)
            {
                part.layer = layer;
            }

            _worldLayers.Clear();
            SetItemVisible(false);
            _item = null;

            return item;
        }

        private void Hold(Transform item)
        {
            int layer = LayerMask.NameToLayer(HeldItemLayer);

            _item = item;

            foreach (Transform part in item.GetComponentsInChildren<Transform>(true))
            {
                _worldLayers[part.gameObject] = part.gameObject.layer;
                part.gameObject.layer = layer;
            }

            SetItemVisible(true);
        }

        private void SetItemVisible(bool isVisible)
        {
            _itemCamera.enabled = isVisible;
            UpdatePostProcessing();
        }

        // Эффекты накладывает только последняя камера, иначе они применились бы к кадру дважды.
        private void UpdatePostProcessing()
        {
            _viewCamera.GetUniversalAdditionalCameraData().renderPostProcessing = _hasPostProcessing && !_itemCamera.enabled;
            _itemCamera.GetUniversalAdditionalCameraData().renderPostProcessing = _hasPostProcessing && _itemCamera.enabled;
        }
    }
}
