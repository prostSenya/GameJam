using System.Collections.Generic;
using Game.Scripts.Highlighting;
using Game.Scripts.Interaction;
using UnityEngine;

namespace Game.Scripts.Player
{
    // Подсвечивает предметы, с которыми сейчас можно взаимодействовать. Вид контура настраивается в материале Highlight.
    public class InteractionHighlighter : MonoBehaviour
    {
        private const int StartBufferSize = 64;

        [SerializeField] private PlayerInteractor _interactor;
        [SerializeField, Min(0f), Tooltip("На каком расстоянии слабо подсвечивать доступные предметы, метры. Ноль — только предмет под прицелом.")]
        private float _nearbyRadius = 2.5f;
        [SerializeField, Min(0f), Tooltip("Как часто искать предметы рядом, секунды.")] private float _searchInterval = 0.1f;

        private readonly List<Highlight> _highlights = new();
        private readonly HashSet<Highlight> _found = new();

        private Collider[] _colliders = new Collider[StartBufferSize];
        private IInteractable _target;
        private Highlight _aimed;
        private float _nextSearchTime;

        // Прицел обновляется в Update.
        private void LateUpdate()
        {
            if (!_interactor.isActiveAndEnabled)
            {
                Clear();
                return;
            }

            if (Time.time >= _nextSearchTime)
            {
                _nextSearchTime = Time.time + _searchInterval;
                FindNearby();
            }

            UpdateAimed();

            foreach (Highlight highlight in _highlights)
            {
                highlight.SetState(GetState(highlight));
            }
        }

        private void OnDisable()
        {
            Clear();
        }

        private HighlightState GetState(Highlight highlight)
        {
            if (!highlight.IsAvailable)
            {
                return HighlightState.None;
            }

            if (highlight == _aimed)
            {
                return HighlightState.Aimed;
            }

            return _found.Contains(highlight) ? HighlightState.Nearby : HighlightState.None;
        }

        private void FindNearby()
        {
            Clear();

            if (_nearbyRadius <= 0f)
            {
                return;
            }

            int count = OverlapNearby();

            for (int i = 0; i < count; i++)
            {
                Highlight highlight = _colliders[i].GetComponentInParent<Highlight>();

                if (highlight != null && _found.Add(highlight))
                {
                    _highlights.Add(highlight);
                }
            }
        }

        private int OverlapNearby()
        {
            while (true)
            {
                int count = Physics.OverlapSphereNonAlloc(transform.position, _nearbyRadius, _colliders,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

                if (count < _colliders.Length)
                {
                    return count;
                }

                _colliders = new Collider[_colliders.Length * 2];
            }
        }

        private void UpdateAimed()
        {
            if (_interactor.Target != _target)
            {
                _target = _interactor.Target;
                _aimed = _target is Component component ? component.GetComponent<Highlight>() : null;
            }

            if (_aimed != null && !_highlights.Contains(_aimed))
            {
                _highlights.Add(_aimed);
            }
        }

        private void Clear()
        {
            foreach (Highlight highlight in _highlights)
            {
                if (highlight != null)
                {
                    highlight.SetState(HighlightState.None);
                }
            }

            _highlights.Clear();
            _found.Clear();
        }
    }
}
