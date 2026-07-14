using JustLoaded.Content;
using JustLoaded.Content.Database;
using JustLoaded.Ex.Attributes;
using JustLoaded.Util;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.BufferedDeserialization;

namespace JustLoaded.Ex.Serializers;

public class DatabaseReferenceDeserializer(IMasterDatabase masterDatabase) : INodeDeserializer {

    private static readonly Type TypeDbRef = typeof(DatabaseReference<>);
    private static readonly Type TypeBoundKey = typeof(BoundContentKey<>);
    
    public bool Deserialize(IParser reader, Type expectedType, Func<IParser, Type, object?> nestedObjectDeserializer, out object? value,
        ObjectDeserializer rootDeserializer) {

        if (expectedType.IsGenericType) {
            var generic = expectedType.GetGenericTypeDefinition();
            Func<ContentKey, ContentKey?, Type, object> constructor;

            if (generic == TypeDbRef) {
                constructor = ConstructDbRef;
            }
            else if(generic == TypeBoundKey) {
                constructor = ConstructBoundKey;
            }
            else {
                value = null;
                return false;
            }
            var contentType = expectedType.GetGenericArguments()[0];


            if (reader.TryConsume<Scalar>(out var scalar)) {
                value = constructor(new ContentKey(scalar.Value), null, contentType);
                return true;
            }
            
            var buffer = new ParserBuffer(reader, 2, -1);

            //TODO Figure out how to not use try-catch
            try {
                var key = nestedObjectDeserializer(buffer, typeof(ContentKey));
                if (key != null) {
                    value = constructor((ContentKey)key, null, contentType);
                    return true;
                }
            }
            catch (YamlException e) {
            }
            
            buffer.Reset();
            var helper = nestedObjectDeserializer(buffer, typeof(HelperDbRef));
            if (helper != null) {
                var helperDbRef = (HelperDbRef)helper;
                value = constructor(helperDbRef.content, helperDbRef.db, contentType);
                return true;
            }
        }
        value = null;
        return false;
    }
    
    public struct HelperDbRef {
        [Required] public ContentKey content;
        [Required] public ContentKey db;
    }

    private object ConstructDbRef(ContentKey id, ContentKey? dbId, Type contentType) {
        return Activator.CreateInstance(TypeDbRef.MakeGenericType(contentType), id, dbId, masterDatabase) ?? throw new YamlException($"Error creating {typeof(DatabaseReference<>) }");
    }
    
    private object ConstructBoundKey(ContentKey id, ContentKey? dbId, Type contentType) {
        return Activator.CreateInstance(TypeBoundKey.MakeGenericType(contentType), id, dbId) ?? throw new YamlException($"Error creating {typeof(BoundContentKey<>) }");
    }
    
}