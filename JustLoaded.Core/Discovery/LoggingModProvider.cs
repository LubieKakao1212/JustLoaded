using JustLoaded.Logger;

namespace JustLoaded.Core.Discovery;

public class LoggingModProvider(IModProvider innerModProvider, ILogger logger) : IModProvider {
    private readonly IModProvider _innerModProvider = innerModProvider;
    private readonly ILogger _logger = logger;

    public IEnumerable<Mod> DiscoverMods() {
        foreach (var mod in _innerModProvider.DiscoverMods()) {
            _logger.Info($"Found {mod.Metadata.ModId}");
            yield return mod;
        }
    }
}