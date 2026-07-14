using JustLoaded.Core;

namespace JustLoaded.Ex.Phases;

using DeserializerBuilder = DeserializerBuilder;

public interface IDeserializerSetupCallback {

    void SetupDeserializer(Phases.DeserializerBuilder builder, ModLoaderSystem modLoader);

}