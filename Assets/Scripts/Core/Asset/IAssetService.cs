using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

public interface IAssetService : IDisposable
{
    UniTask InitializeAsync();
    UniTask<T> LoadAssetAsync<T>(string address) where T : UnityEngine.Object;
    UniTask<Sprite> LoadSpriteFromAtlasAsync(string atlasAddress, string spriteName);
    UniTask<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : UnityEngine.Object;
}
