using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Common
{
    public static class Points
    {
        public static Vector3 GetFarthest(IReadOnlyList<Transform> points, Vector3 from)
        {
            if (points.Count == 0)
            {
                throw new ArgumentException("Список точек пуст.", nameof(points));
            }

            Vector3 farthest = points[0].position;

            for (int i = 1; i < points.Count; i++)
            {
                if ((points[i].position - from).sqrMagnitude > (farthest - from).sqrMagnitude)
                {
                    farthest = points[i].position;
                }
            }

            return farthest;
        }
    }
}
