using System.Collections.Generic;
using Game.Scripts.Highlighting;
using UnityEngine;

namespace Game.Scripts.AppleCutting
{
    // Целое яблоко, собранное из долек. Начало координат — нижняя точка яблока.
    public class Apple : MonoBehaviour
    {
        [SerializeField, Tooltip("Слева направо.")] private Transform[] _slices = new Transform[0];
        [SerializeField, Tooltip("Подсвечивает дольки, пока по ним нужно кликнуть.")] private Highlight _highlight;

        public IReadOnlyList<Transform> Slices => _slices;
        public Highlight Highlight => _highlight;
    }
}
