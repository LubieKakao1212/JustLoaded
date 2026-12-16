namespace JustLoaded.Loading;

[AttributeUsage(validOn: AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class CreateDbAttribute(string contentId) : Attribute {

    public string ContentId { get; } = contentId;
}