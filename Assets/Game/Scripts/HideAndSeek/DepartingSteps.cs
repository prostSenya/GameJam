using UnityEngine;

namespace Game.Scripts.HideAndSeek
{
    // Считает шаги мамы, после которых она оказалась дальше от укрытия, чем до них.
    public class DepartingSteps
    {
        private readonly Vector3 _spot;
        private readonly float _stepLength;

        private Vector3 _previousPosition;
        private float _stepStartDistance;
        private float _walked;

        public int Count { get; private set; }

        public DepartingSteps(Vector3 spot, Vector3 startPosition, float stepLength)
        {
            _spot = spot;
            _stepLength = stepLength;
            _previousPosition = startPosition;
            _stepStartDistance = GetDistance(startPosition);
        }

        public void Track(Vector3 position)
        {
            _walked += Vector3.Distance(_previousPosition, position);
            _previousPosition = position;

            if (_walked < _stepLength)
            {
                return;
            }

            float distance = GetDistance(position);

            if (distance > _stepStartDistance)
            {
                Count++;
            }

            _walked = 0f;
            _stepStartDistance = distance;
        }

        private float GetDistance(Vector3 position)
        {
            return Vector3.Distance(_spot, position);
        }
    }
}
