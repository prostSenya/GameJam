using System;
using Game.Scripts.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace Game.Scripts.UI
{
    // Открывается и закрывается по Esc в любой момент. Пока открыт, игра стоит.
    public class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private InputActionReference _toggleAction;
        [SerializeField] private GameObject _panel;
        [SerializeField] private VolumeSlider[] _sliders = new VolumeSlider[0];

        private IGamePause _pause;
        private IAudioVolumes _volumes;

        [Inject]
        public void Construct(IGamePause pause, IAudioVolumes volumes)
        {
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
            _volumes = volumes ?? throw new ArgumentNullException(nameof(volumes));
        }

        private void OnEnable()
        {
            _toggleAction.action.Enable();
        }

        private void Update()
        {
            if (!_toggleAction.action.WasPressedThisFrame())
            {
                return;
            }

            if (_pause.IsPaused)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        private void OnDisable()
        {
            _toggleAction.action.Disable();
        }

        private void Open()
        {
            _pause.Pause(_toggleAction.action);
            _panel.SetActive(true);

            foreach (VolumeSlider slider in _sliders)
            {
                slider.Show(_volumes);
            }
        }

        private void Close()
        {
            _panel.SetActive(false);
            _volumes.Save();
            _pause.Resume();
        }
    }
}
