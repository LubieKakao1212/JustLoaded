using JustLoaded.Core.Entrypoint;
using JustLoaded.Core.Loading;

namespace JustLoaded.Core;

public class DefaultModInitializer : IModInitializer {

    public static readonly DefaultModInitializer Instance = new();

    public void SystemInit(Mod thisMod, OrderedResolver<ILoadingPhase> phases) {

    }

}