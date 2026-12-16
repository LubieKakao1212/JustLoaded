using JustLoaded.Core;
using JustLoaded.Util;

namespace JustLoaded.Discovery.Reflect;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class ModAttribute(string modId) : Attribute {

    public readonly string modId = modId;
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
public sealed class ModRelationAttribute(string relatedModId, ModDependencyType type, Order order) : Attribute {

    public readonly string relatedModId = relatedModId;
    public readonly ModDependencyType type = type;
    public readonly Order order = order;
}