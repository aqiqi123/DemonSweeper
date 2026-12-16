using Cysharp.Threading.Tasks;
using System.Threading;
using System.Threading.Tasks;
using VContainer.Unity;

public class GameEntry : IAsyncStartable
{
    private readonly IAssetService _assetService;
    private readonly IConfigService _configService;
    private readonly IAudioService _audioService;

    public GameEntry(
        IAssetService assetService,
        IConfigService configService,
        IAudioService audioService)
    {
        _assetService = assetService;
        _configService = configService;
        _audioService = audioService;
    }

    public async UniTask StartAsync(CancellationToken cancellation = default)
    {
        await _assetService.InitializeAsync();
        await _configService.LoadAllConfigsAsync();
    }
}
