namespace JustLoaded.Core.Discovery;

public class CombinedModProvider(params IModProvider[] modProviders) : IModProvider {

    private readonly IModProvider[] _modProviders = modProviders;

    public IEnumerable<Mod> DiscoverMods() {
        return _modProviders.SelectMany((provider) => provider.DiscoverMods());
    }
}