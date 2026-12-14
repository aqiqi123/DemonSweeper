using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

public class AddressableAssetService : IAssetService
{
    private readonly Dictionary<string, AsyncOperationHandle> _singleHandles = new();
    private readonly List<AsyncOperationHandle> _batchHandles = new();

    public async UniTask InitializeAsync()
    {
        await Addressables.InitializeAsync().ToUniTask();
    }

    public async UniTask<T> LoadAssetAsync<T>(string address) where T : UnityEngine.Object
    {
        if (_singleHandles.TryGetValue(address, out var existingHandle))
        {
            await existingHandle.ToUniTask();
            return (T)existingHandle.Result;
        }

        var handle = Addressables.LoadAssetAsync<T>(address);
        _singleHandles[address] = handle;

        await handle.ToUniTask();
        return (T)handle.Result;
    }

    public async UniTask<Sprite> LoadSpriteFromAtlasAsync(string atlasAddress, string spriteName)
    {
        var atlas = await LoadAssetAsync<SpriteAtlas>(atlasAddress);
        return atlas.GetSprite(spriteName);
    }

    public async UniTask<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : UnityEngine.Object
    {
        var handle = Addressables.LoadAssetsAsync<T>(label, null);
        _batchHandles.Add(handle);

        await handle.ToUniTask();
        return handle.Result;
    }

    public void Dispose()
    {
        foreach (var handle in _singleHandles.Values)
        {
            Addressables.Release(handle);
        }
        _singleHandles.Clear();

        foreach (var handle in _batchHandles)
        {
            Addressables.Release(handle);
        }
        _batchHandles.Clear();
    }
}
