namespace JustLoaded.Ex.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class DefAttribute(string identifier) : Attribute {

    public string Identifier { get; } = identifier;
    
}