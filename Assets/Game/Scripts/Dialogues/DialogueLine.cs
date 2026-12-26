using System;
using Game.Scripts.Audio;
using UnityEngine;

namespace Game.Scripts.Dialogues
{
    [Serializable]
    public class DialogueLine
    {
        [SerializeField] private DialogueSpeaker _speaker;
        [SerializeField, TextArea] private string _text;
        [SerializeField, Tooltip("Озвучка. Без неё время показа зависит от длины текста.")] private AudioAsset _voice;

        public DialogueSpeaker Speaker => _speaker;
        public string Text => _text;
        public AudioAsset Voice => _voice;
    }
}
