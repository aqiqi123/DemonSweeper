using cfg;
using Cysharp.Threading.Tasks;
using Luban;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class LubanConfigService : IConfigService
{
    private const string ConfigLabel = "LubanConfig";

    private readonly IAssetService _assetService;
    private readonly Dictionary<string, byte[]> _rawBytes = new();

    public Tables Tables { get; private set; }

    public LubanConfigService(IAssetService assetService)
    {
        _assetService = assetService;
    }

    public async UniTask LoadAllConfigsAsync()
    {
        IList<TextAsset> assets = await _assetService.LoadAssetsByLabelAsync<TextAsset>(ConfigLabel);

        _rawBytes.Clear();
        foreach(var asset in assets)
        {
            _rawBytes[asset.name] = asset.bytes;
        }

        Tables = new Tables(LoadByteBuf);
        _rawBytes.Clear();
    }

    private ByteBuf LoadByteBuf(string tableName)
    {
        return new ByteBuf(_rawBytes[tableName]);
    }
}
