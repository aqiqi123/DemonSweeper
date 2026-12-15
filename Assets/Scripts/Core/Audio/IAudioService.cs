
using Cysharp.Threading.Tasks;

public interface IAudioService
{
    bool IsMuted { get; }
    UniTask PlayBgmAsync(string address);
    UniTaskVoid PlaySfxAsync(string address);
    void SetMute(bool mute);
}
