using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IAssetService, AddressableAssetService>(Lifetime.Singleton);
        builder.Register<IConfigService, LubanConfigService>(Lifetime.Singleton);
        builder.Register<UnityAudioService>(Lifetime.Singleton).AsImplementedInterfaces();

        builder.RegisterEntryPoint<GameEntry>();
    }
}
