using UnityEngine;

namespace Game.Scripts.Infrastructure.AssetManagement
{
    public interface IAssetProvider
    {
        T Load<T>(string path) where T : Object;
    }
}
