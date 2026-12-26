using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Game.Scripts.Infrastructure.SaveLoad
{
    public class SaveLoadService : ISaveLoadService
    {
        private const string FileName = "progress.json";

        private readonly List<IProgressReader> _readers = new();
        private readonly string _filePath = Path.Combine(Application.persistentDataPath, FileName);

        private PlayerProgress _progress = new();

        public void Register(IProgressReader reader)
        {
            if (!_readers.Contains(reader))
            {
                _readers.Add(reader);
            }
        }

        public void Unregister(IProgressReader reader)
        {
            _readers.Remove(reader);
        }

        public void Save()
        {
            foreach (IProgressReader reader in _readers)
            {
                if (reader is IProgressWriter writer)
                {
                    writer.WriteProgress(_progress);
                }
            }

            File.WriteAllText(_filePath, JsonUtility.ToJson(_progress));
        }

        public void Load()
        {
            _progress = File.Exists(_filePath)
                ? JsonUtility.FromJson<PlayerProgress>(File.ReadAllText(_filePath))
                : new PlayerProgress();

            foreach (IProgressReader reader in _readers)
            {
                reader.ReadProgress(_progress);
            }
        }
    }
}
