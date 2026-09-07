using System.Reflection;
using JustLoaded.Core;
using JustLoaded.Core.Reflect;
using JustLoaded.Ex.Attributes;
using JustLoaded.Ex.Util;
using JustLoaded.Loading;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.BufferedDeserialization.TypeDiscriminators;
using YamlDotNet.Serialization.NamingConventions;

namespace JustLoaded.Ex.Phases;

public class ConstructDeserializerPhase(string? defaultModId = null) : EntrypointLoadingPhase<IDeserializerSetupCallback> {

    private readonly DeserializerBuilder _builder = new();

    private readonly List<INodeDeserializer> _deserializers = new();
    
    protected override void HandleEntrypointFor(Mod mod, IDeserializerSetupCallback entrypoint, ModLoaderSystem modLoader) { 
        entrypoint.SetupDeserializer(_builder, modLoader);
    }

    protected override void Finish(ModLoaderSystem modLoader) {
        Dictionary<Type, Dictionary<string, Type>> mappings = new();

        foreach (var (modId, type) in modLoader.GetAllModTypesByAttribute<SubTypeAttribute>()) {
            var attrib = type.GetCustomAttribute<SubTypeAttribute>()!;

            var mapping = mappings.GetOrSetToDefaultLazy(attrib.BaseType, t => new Dictionary<string, Type>());
            mapping.Add($"{modId}:{attrib.Key}", type);
            if (modId == defaultModId) {
                mapping.Add($"{attrib.Key}", type);
            }
        }
        
        foreach (var mapping in mappings) {
            _builder.AddDiscriminator(new KeyValueTypeDiscriminator(mapping.Key, "type", mapping.Value));
        }
        
        modLoader.AddAttachment<IDeserializer>(_builder.MakeDeserializer());
    }
}

public class DeserializerBuilder {

    private readonly List<INodeDeserializer> _deserializers = new();
    private readonly List<ITypeDiscriminator> _discriminators = new();
    
    public DeserializerBuilder AddDeserializer(INodeDeserializer deserializer) {
        _deserializers.Add(deserializer);
        return this;
    }

    public DeserializerBuilder AddDiscriminator(ITypeDiscriminator discriminator) {
        _discriminators.Add(discriminator);
        return this;
    }

    public IDeserializer MakeDeserializer() {
        var builder = new YamlDotNet.Serialization.DeserializerBuilder()
            .WithEnforceNullability()
            .WithEnforceRequiredMembers()
            .WithNamingConvention(CamelCaseNamingConvention.Instance);

        foreach (var nodeDeserializer in _deserializers) {
            builder.WithNodeDeserializer(nodeDeserializer);
        }

        builder.WithTypeDiscriminatingNodeDeserializer(o => {
        foreach (var discriminator in _discriminators) {
            o.AddTypeDiscriminator(discriminator);
        }});

        return builder.Build();
    }
    
}
