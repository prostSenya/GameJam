using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Scripts.Infrastructure.AssetManagement
{
    public class ResourcesAssetProvider : IAssetProvider
    {
        public T Load<T>(string path) where T : Object
        {
            T asset = Resources.Load<T>(path);

            if (asset == null)
            {
                throw new InvalidOperationException($"В Resources нет ассета {typeof(T).Name} по пути '{path}'.");
            }

            return asset;
        }
    }
}
