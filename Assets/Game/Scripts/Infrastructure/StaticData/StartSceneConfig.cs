using UnityEngine;

namespace Game.Scripts.Infrastructure.StaticData
{
    [CreateAssetMenu(fileName = "StartSceneConfig", menuName = "Game/Static Data/Start Scene Config", order = 0)]
    public class StartSceneConfig : ScriptableObject
    {
        [SerializeField] private string _sceneName;

        public string SceneName => _sceneName;
    }
}
