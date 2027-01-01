using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Dialogues
{
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Game/Dialogues/Dialogue", order = 0)]
    public class DialogueAsset : ScriptableObject
    {
        [SerializeField, Tooltip("Мама стоит на месте и не взаимодействует с предметами. Обзор свободен.")]
        private bool _blocksMovement;

        [SerializeField] private DialogueLine[] _lines = new DialogueLine[0];

        public bool BlocksMovement => _blocksMovement;
        public IReadOnlyList<DialogueLine> Lines => _lines;
    }
}
