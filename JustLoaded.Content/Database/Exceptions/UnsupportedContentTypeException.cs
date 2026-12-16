namespace JustLoaded.Content.Database.Exceptions; 
public class UnsupportedContentTypeException(Type targetType, Type[] supportedTypes) : ApplicationException(
    $"Database does not support Type: {targetType}. " +
        $"Supported Types: {supportedTypes.Aggregate("", (result, current) => result + ", " + current.ToString())}") {
    public readonly Type targetType = targetType;
    public readonly Type[] supportedTypes = supportedTypes;
}
