using Game.Scripts.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class VolumeSlider : MonoBehaviour
    {
        [SerializeField] private VolumeChannel _channel;
        [SerializeField, Tooltip("От 0 до 1.")] private Slider _slider;
        [SerializeField] private TMP_Text _valueText;

        private IAudioVolumes _volumes;

        private void Awake()
        {
            _slider.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnDestroy()
        {
            _slider.onValueChanged.RemoveListener(OnValueChanged);
        }

        public void Show(IAudioVolumes volumes)
        {
            _volumes = volumes;
            _slider.SetValueWithoutNotify(volumes.Get(_channel));
            UpdateText();
        }

        private void OnValueChanged(float value)
        {
            _volumes.Set(_channel, value);
            UpdateText();
        }

        private void UpdateText()
        {
            _valueText.text = $"{Mathf.RoundToInt(_slider.value * 100f)}%";
        }
    }
}
