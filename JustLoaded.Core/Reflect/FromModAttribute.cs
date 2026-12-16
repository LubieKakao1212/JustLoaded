namespace JustLoaded.Core.Reflect;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class FromModAttribute(string modId) : Attribute {

    public readonly string modId = modId;
}