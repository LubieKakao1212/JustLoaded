namespace JustLoaded.Loading;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class RegisterContentAttribute(string? id = null, string? databaseId = null) : Attribute {

    public readonly string? id = id;

    public readonly string? databaseId = databaseId;
}

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class ContentContainerAttribute : Attribute {
}