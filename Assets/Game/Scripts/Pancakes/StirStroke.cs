using UnityEngine;

namespace Game.Scripts.Pancakes
{
    /// <summary>
    /// Круги венчиком вокруг середины миски. Направление не важно, сделанное не пропадает.
    /// </summary>
    public class StirStroke
    {
        private const float FullTurn = 360f;

        private readonly float _minRadius;

        private Vector2 _previous;
        private bool _isStirring;

        public float Turns { get; private set; }

        /// <param name="minRadius">Ближе к середине угол скачет, такие движения не считаются.</param>
        public StirStroke(float minRadius)
        {
            _minRadius = minRadius;
        }

        /// <summary>Нажатый венчик сдвинулся.</summary>
        /// <param name="point">Положение относительно середины миски.</param>
        public void Move(Vector2 point)
        {
            if (point.magnitude < _minRadius)
            {
                Release();
                return;
            }

            if (_isStirring)
            {
                Turns += Vector2.Angle(_previous, point) / FullTurn;
            }

            _previous = point;
            _isStirring = true;
        }

        public void Release()
        {
            _isStirring = false;
        }
    }
}
