using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using VContainer.Unity;

public class UnityAudioService : IAudioService, IInitializable, IDisposable
{
    private readonly IAssetService _assetService;
    private GameObject _root;
    private AudioSource _bgmSource;
    private AudioSource _sfxSource;

    public bool IsMuted { get; private set; }

    public UnityAudioService(IAssetService assetService)
    {
        _assetService = assetService;
    }

    public void Initialize()
    {
        _root = new GameObject("[AudioService]");
        UnityEngine.Object.DontDestroyOnLoad(_root);

        _bgmSource = _root.AddComponent<AudioSource>();
        _bgmSource.loop = true;

        _sfxSource = _root.AddComponent<AudioSource>();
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

    public void Dispose()
    {
        if (_root != null)
            UnityEngine.Object.Destroy(_root);
    }
}
