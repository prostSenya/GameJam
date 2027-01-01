using System;
using UnityEngine;

namespace Game.Scripts.Dialogues
{
    [CreateAssetMenu(fileName = "DialogueConfig", menuName = "Game/Static Data/Dialogue Config", order = 2)]
    public class DialogueConfig : ScriptableObject
    {
        [SerializeField] private SpeakerName[] _speakerNames = new SpeakerName[0];
        [SerializeField, Min(0f), Tooltip("Время показа реплики без озвучки, секунд на символ.")] private float _secondsPerCharacter = 0.065f;
        [SerializeField, Min(0f)] private float _minLineDuration = 1.6f;
        [SerializeField, Min(0f)] private float _pauseBetweenLines = 0.25f;
        [SerializeField, Min(0f), Tooltip("Дальше этого расстояния не слышно голоса, который звучит из точки сцены, метры.")] private float _voiceDistance = 15f;

        public float PauseBetweenLines => _pauseBetweenLines;
        public float VoiceDistance => _voiceDistance;

        public string GetSpeakerName(DialogueSpeaker speaker)
        {
            foreach (SpeakerName speakerName in _speakerNames)
            {
                if (speakerName.Speaker == speaker)
                {
                    return speakerName.Name;
                }
            }

            throw new InvalidOperationException($"В {name} нет имени для {speaker}.");
        }

        public float GetDuration(DialogueLine line)
        {
            return line.Voice != null
                ? line.Voice.MaxDuration
                : Mathf.Max(_minLineDuration, line.Text.Length * _secondsPerCharacter);
        }

        [Serializable]
        private class SpeakerName
        {
            [SerializeField] private DialogueSpeaker _speaker;
            [SerializeField] private string _name;

            public DialogueSpeaker Speaker => _speaker;
            public string Name => _name;
        }
    }
}
