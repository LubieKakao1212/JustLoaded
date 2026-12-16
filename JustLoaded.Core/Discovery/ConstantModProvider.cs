namespace JustLoaded.Core.Discovery;

public class ConstantModProvider(params Mod[] mods) : IModProvider {

    private readonly Mod[] _mods = mods;

    public IEnumerable<Mod> DiscoverMods() {
        return _mods;
    }
}