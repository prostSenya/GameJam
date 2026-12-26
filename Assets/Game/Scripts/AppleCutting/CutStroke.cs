using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    /// <summary>
    /// Одно движение ножом вдоль линии. X точки — отклонение от линии, Y — положение вдоль неё, ноль в середине.
    /// </summary>
    public class CutStroke
    {
        private readonly float _halfLength;
        private readonly float _startZone;
        private readonly float _tolerance;

        // Знак конца, к которому идёт нож. Ноль — разрез ещё не начат.
        private float _direction;

        public bool IsStarted => _direction != 0f;

        /// <param name="halfLength">Половина длины линии.</param>
        /// <param name="startZone">На каком расстоянии от конца линии можно начать разрез.</param>
        /// <param name="tolerance">Допустимое отклонение от линии.</param>
        public CutStroke(float halfLength, float startZone, float tolerance)
        {
            _halfLength = halfLength;
            _startZone = startZone;
            _tolerance = tolerance;
        }

        /// <returns>true, если нож дошёл до другого конца линии.</returns>
        public bool Move(Vector2 point)
        {
            if (Mathf.Abs(point.x) > _tolerance)
            {
                Cancel();
                return false;
            }

            if (!IsStarted)
            {
                TryStart(point.y);
                return false;
            }

            return point.y * _direction >= _halfLength;
        }

        public void Cancel()
        {
            _direction = 0f;
        }

        private void TryStart(float position)
        {
            if (Mathf.Abs(position) >= _halfLength - _startZone)
            {
                _direction = -Mathf.Sign(position);
            }
        }
    }
}
