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
        if (string.IsNullOrEmpty(address))
            return null;

        if (_singleHandles.TryGetValue(address, out var existingHandle))
        {
            if (existingHandle.IsValid())
            {
                await existingHandle.ToUniTask();
                return existingHandle.Result as T;
            }
            _singleHandles.Remove(address);
        }

        var handle = Addressables.LoadAssetAsync<T>(address);
        _singleHandles[address] = handle;

        await handle.ToUniTask();

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            return handle.Result;
        }

        Debug.LogError($"[AssetService] 加载资源失败: {address}");
        _singleHandles.Remove(address);
        return null;
    }

    public async UniTask<Sprite> LoadSpriteFromAtlasAsync(string atlasAddress, string spriteName)
    {
        var atlas = await LoadAssetAsync<SpriteAtlas>(atlasAddress);
        if (atlas == null)
            return null;

        var sprite = atlas.GetSprite(spriteName);
        if (sprite == null)
        {
            Debug.LogWarning($"[AssetService] 图集 {atlasAddress} 中找不到子图: {spriteName}");
        }
        return sprite;
    }

    public async UniTask<IList<T>> LoadAssetsByLabelAsync<T>(string label) where T : UnityEngine.Object
    {
        var handle = Addressables.LoadAssetsAsync<T>(label, null);
        _batchHandles.Add(handle);

        await handle.ToUniTask();

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            return handle.Result;
        }

        Debug.LogError($"[AssetService] 按标签批量加载失败: {label}");
        return new List<T>();
    }

    public void Dispose()
    {
        foreach (var handle in _singleHandles.Values)
        {
            if (handle.IsValid())
                Addressables.Release(handle);
        }
        _singleHandles.Clear();

        foreach (var handle in _batchHandles)
        {
            if (handle.IsValid())
                Addressables.Release(handle);
        }
        _batchHandles.Clear();
    }
}
