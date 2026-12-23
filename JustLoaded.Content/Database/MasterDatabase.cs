using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Database;

/// <summary>
/// MasterDatabase contains <see cref="IContentDatabase"/> instances <br/>
/// Contains a reference to itself under key "core:database"
public class MasterDatabase : ContentDatabase<IContentDatabase>, IMasterDatabase {
    /// <summary>
    /// The key under which <see cref="MasterDatabase"/> is self registered
    /// </summary>
    public static readonly ContentKey MasterDatabaseKey = new("core", "database");
    
    private readonly Dictionary<Type, ContentKey> _keysByType = new();
    
    public MasterDatabase() {
        RegisterDatabase(MasterDatabaseKey, typeof(IContentDatabase), this, DBRegistrationType.Main);
    }
    
    public ContentKey? KeyByContentType(Type type)
    {
        if (_keysByType.TryGetValue(type, out var key))
        {
            return key;
        }
        return null;
    }

    /// <summary>
    /// Creates a new <see cref="ContentDatabase{TContent}"/> and registers it to this <see cref="MasterDatabase"/>
    /// </summary>
    /// <param name="key">The <see cref="ContentKey"/> associated with the created database</param>
    /// <param name="registrationType"></param>
    /// <returns>The created <see cref="IContentDatabase{TContent}"/></returns>
    public IContentDatabase<TContent> CreateDatabase<TContent>(ContentKey key, DBRegistrationType registrationType = DBRegistrationType.Any) where TContent : class 
    {
        var db = new ContentDatabase<TContent>();
        RegisterDatabase(key, typeof(TContent), db, registrationType);
        return db;
    }

    public void RegisterDatabase<TContent>(ContentKey key, ContentDatabase<TContent> database, DBRegistrationType registrationType = DBRegistrationType.Any) where TContent : class {
        RegisterDatabase(key, typeof(TContent), database, registrationType);
    }
    
    public void RegisterDatabase<TContent>(ContentKey key, IContentDatabase database, DBRegistrationType registrationType = DBRegistrationType.Any) where TContent : class {
        RegisterDatabase(key, typeof(TContent), database, registrationType);
    }
    
    public void RegisterDatabase(ContentKey key, Type? type, IContentDatabase database, DBRegistrationType registrationType = DBRegistrationType.Any)
    {
        if (IsLocked)
        {
            throw new DatabaseLockedException();
        }

        if (type != null)
        {
            AssertContentType(database, type);
        }

        switch (registrationType)
        {
            case DBRegistrationType.Any:
                if (type != null && !_keysByType.ContainsKey(type))
                {
                    goto case DBRegistrationType.Main;
                }
                goto case DBRegistrationType.Secondary;
            case DBRegistrationType.Main:
                if (type == null)
                {
                    throw new ContentRegistrationException($"Failed to register Main database [{key}] for type null");
                }
                if (_keysByType.ContainsKey(type))
                {
                    throw new ContentRegistrationException($"Failed to register Main database [{key}] for type: {type}, type already set");
                }
                if (!TryAddContent(key, database))
                {
                    throw new ContentRegistrationException($"Failed to register Main database [{key}] for type: {type}, key already set");
                }
                _keysByType.Add(type, key);
                return;
            case DBRegistrationType.Secondary:
                if (!TryAddContent(key, database))
                {
                    throw new ContentRegistrationException($"Failed to register Secondary database [{key}], key already set");
                }
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(registrationType), registrationType, null);
        }
    }
    
    public IContentDatabase GetDatabase(ContentKey? key, Type type) {
        if (key == null) {
            key = KeyByContentType(type);
        }

        if (key == null) {
            throw new KeyNotFoundException($"No registered database for content type {type}");
        }
        
        var db = GetContent(key.Value);
        if (db == null) {
            throw new KeyNotFoundException($"Database with key {key} could not be found");
        }

        AssertContentType(db, type);

        return db;
    }
    
    private static void AssertContentType(IContentDatabase db, Type contentType)
    {
        if (!db.IsTypeSupported(contentType)) 
        { 
            throw new UnsupportedContentTypeException(contentType, db.SupportedContentTypes);
        }
    }
}
