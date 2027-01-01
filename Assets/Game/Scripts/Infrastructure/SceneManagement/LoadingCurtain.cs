using UnityEngine;

namespace Game.Scripts.Infrastructure.SceneManagement
{
    public class LoadingCurtain : MonoBehaviour, ILoadingCurtain
    {
        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
