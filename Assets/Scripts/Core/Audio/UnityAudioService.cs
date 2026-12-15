using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;

public class UnityAudioService : IAudioService
{
    private readonly IAssetService _assetService;
    private readonly AudioSource _bgmSource;
    private readonly AudioSource _sfxSource;

    public bool IsMuted { get; private set; }

    public UnityAudioService(IAssetService assetService)
    {
        _assetService = assetService;

        var root = new GameObject("[AudioService]");
        Object.DontDestroyOnLoad(root);

        _bgmSource = root.AddComponent<AudioSource>();
        _bgmSource.loop = true;

        _sfxSource = root.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
    }

    public async UniTask PlayBgmAsync(string address)
    {
        var clip = await _assetService.LoadAssetAsync<AudioClip>(address);
        if (_bgmSource.clip == clip)
            return;

        _bgmSource.clip = clip;
        _bgmSource.Play();
    }

    public async UniTaskVoid PlaySfxAsync(string address)
    {
        if (IsMuted)
            return;

        var clip = await _assetService.LoadAssetAsync<AudioClip>(address);
        _sfxSource.PlayOneShot(clip);
    }

    public void SetMute(bool mute)
    {
        IsMuted = mute;
        _bgmSource.mute = mute;
        _sfxSource.mute = mute;
    }
}
