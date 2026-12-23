using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Database;

public interface IMasterDatabase : IContentDatabase<IContentDatabase>, IDatabaseRegistrationContext {
    public ContentKey? KeyByContentType<TContent>() where TContent : class
    {
        return KeyByContentType(typeof(TContent));
    }
    
    public ContentKey? KeyByContentType(Type type);
    
    public IContentDatabase GetDatabase<TContent>() where TContent : class
    {
        return GetDatabase<TContent>(null);
    }
    
    /// <returns>Acquired <see cref="IContentDatabase"/> is guaranteed to support <typeparamref name="TContent"/> and is guaranteed to not be null</returns>
    /// <exception cref="KeyNotFoundException">If there is no database registered for <typeparamref name="TContent"/> or under the specified <paramref name="key"/></exception>
    /// <exception cref="UnsupportedContentTypeException">If the database under <paramref name="key"/> does not support <typeparamref name="TContent"/></exception>
    public IContentDatabase GetDatabase<TContent>(ContentKey? key) where TContent : class {
        return GetDatabase(key, typeof(TContent));
    }
    
    /// <returns>Acquired <see cref="IContentDatabase"/> is guaranteed to support <paramref name="contentType"/> and is guaranteed to not be null</returns>
    /// <exception cref="KeyNotFoundException">If there is no database registered for <paramref name="contentType"/> or under the specified <paramref name="key"/></exception>
    /// <exception cref="UnsupportedContentTypeException">If the database under <paramref name="key"/> does not support <paramref name="contentType"/></exception>
    public IContentDatabase GetDatabase(ContentKey? key, Type contentType);
}
