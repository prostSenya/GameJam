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

        // Знак конца, к которому идёт нож, и самая дальняя точка на пути к нему.
        private float _direction;
        private float _reached;

        public CutStrokeState State { get; private set; }

        /// <summary>Движение начато с того конца линии, где положение вдоль неё больше нуля.</summary>
        public bool IsFromPositiveEnd => _direction < 0f;

        /// <summary>Самая дальняя точка вдоль линии, до которой дошло движение.</summary>
        public float ReachedPosition => _reached * _direction;

        /// <param name="halfLength">Половина длины линии.</param>
        /// <param name="startZone">На каком расстоянии от конца линии можно начать разрез.</param>
        /// <param name="tolerance">Допустимое отклонение от линии.</param>
        public CutStroke(float halfLength, float startZone, float tolerance)
        {
            _halfLength = halfLength;
            _startZone = startZone;
            _tolerance = tolerance;
        }

        /// <summary>Нажатый нож сдвинулся. Неудачное движение можно начать заново с любого конца линии.</summary>
        public void Move(Vector2 point)
        {
            if (Mathf.Abs(point.x) > _tolerance)
            {
                State = CutStrokeState.Wrong;
                return;
            }

            if (State != CutStrokeState.Cutting && !TryStart(point.y))
            {
                State = CutStrokeState.Wrong;
                return;
            }

            _reached = Mathf.Max(_reached, point.y * _direction);

            if (_reached >= _halfLength)
            {
                State = CutStrokeState.Completed;
            }
        }

        /// <summary>Нож поднят раньше конца линии.</summary>
        public void Release()
        {
            State = CutStrokeState.Idle;
        }

        public bool IsPassed(float position)
        {
            return State == CutStrokeState.Completed
                   || State == CutStrokeState.Cutting && position * _direction <= _reached;
        }

        private bool TryStart(float position)
        {
            if (Mathf.Abs(position) < _halfLength - _startZone)
            {
                return false;
            }

            _direction = -Mathf.Sign(position);
            _reached = position * _direction;
            State = CutStrokeState.Cutting;

            return true;
        }
    }
}
