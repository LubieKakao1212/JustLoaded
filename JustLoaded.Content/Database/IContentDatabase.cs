using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Database
{
    public interface IContentDatabase {
        
        delegate void ContentAddedCallback<TContent>(ContentKey key, ref TContent content) where TContent : class;
        event Action Locked;
        
        bool IsLocked { get; }
        Type[] SupportedContentTypes { get; }

        void Lock();
        
        /// <summary>
        /// Gets the content registered under the given <paramref name="key"/>, or default if not found.
        /// </summary>
        /// <exception cref="UnsupportedContentTypeException">When this <see cref="IContentDatabase"/> does not support given <typeparamref name="TContent"/> content Type</exception>
        /// <returns>Requested Content, or default if not found</returns>
        TContent? GetContent<TContent>(ContentKey key) where TContent : class;
        
        /// <summary>
        /// Adds content under the given <paramref name="key"/>.
        /// </summary>
        /// <exception cref="UnsupportedContentTypeException">When this <see cref="IContentDatabase"/> does not support given <typeparamref name="TContent"/> content Type</exception>
        /// <exception cref="DatabaseLockedException">When this database is locked (<see cref="IsLocked"/>)</exception>
        /// <exception cref="ArgumentException">When content with the given <paramref name="key"/> already exists</exception>
        void AddContent<TContent>(ContentKey key, TContent value) where TContent : class;
        
        /// <summary>
        /// Overload of <see cref="AddContent{TContent}"/> for use with reflection. <br/>
        /// If you are not using reflection and know the type at compile time, use <see cref="AddContent{TContent}"/>
        /// </summary>
        /// <inheritdoc cref="AddContent{TContent}"/>
        void AddContent(ContentKey key, Type type, object value);

        /// <summary>
        /// Attempts to add content under the given <paramref name="key"/>.
        /// </summary>
        /// <exception cref="UnsupportedContentTypeException">When this <see cref="IContentDatabase"/> does not support given <typeparamref name="TContent"/> content Type</exception>
        /// <exception cref="DatabaseLockedException">When this database is locked (<see cref="IsLocked"/>)</exception>
        /// <returns>True if element was successfully added, False if given key already exists</returns>
        bool TryAddContent<TContent>(ContentKey key, TContent value) where TContent : class;
        
        /// <summary>
        /// Overload of <see cref="TryAddContent{TContent}"/> for use with reflection. <br/>
        /// If you are not using reflection and know the type at compile time, use <see cref="TryAddContent{TContent}"/>
        /// </summary>
        /// <inheritdoc cref="TryAddContent{TContent}"/>
        bool TryAddContent(ContentKey key, Type type, object value);
        
        void RegisterContentAddedCallback<TContent>(ContentAddedCallback<TContent> callback) where TContent : class;
        
        IEnumerable<ContentKey> GetContentKeys<TContent>() where TContent : class;
        IEnumerable<KeyValuePair<ContentKey, TContent>> GetContentEntries<TContent>() where TContent : class;
        IEnumerable<TContent> GetContentValues<TContent>() where TContent : class;
    
        bool IsTypeSupported(Type type)
        {
            return SupportedContentTypes.Contains(type);
        }
    }

    public interface IContentDatabase<TContent> : IContentDatabase where TContent : class {
        
        event ContentAddedCallback<TContent> ContentAdded;
        
        IEnumerable<TContent> ContentValues { get; }
        IEnumerable<KeyValuePair<ContentKey, TContent>> ContentEntries { get; }
        IEnumerable<ContentKey> ContentKeys { get; }

        Type[] IContentDatabase.SupportedContentTypes => new[] { typeof(TContent) };

        void IContentDatabase.RegisterContentAddedCallback<TContent1>(ContentAddedCallback<TContent1> callback) {
            AssertType<TContent1>();
            ContentAdded += callback as ContentAddedCallback<TContent>;
        }

        IEnumerable<ContentKey> IContentDatabase.GetContentKeys<TContent1>() {
            AssertType<TContent1>();
            return ContentKeys;
        }

        IEnumerable<KeyValuePair<ContentKey, TContent1>> IContentDatabase.GetContentEntries<TContent1>() {
            AssertType<TContent1>();
            return (IEnumerable<KeyValuePair<ContentKey, TContent1>>)ContentEntries;
        }

        IEnumerable<TContent1> IContentDatabase.GetContentValues<TContent1>() {
            AssertType<TContent1>();
            return (IEnumerable<TContent1>)ContentValues;
        }

        TContent? GetContent(ContentKey key);
        
        void AddContent(ContentKey key, TContent value);
        
        bool TryAddContent(ContentKey key, TContent value);

        TContent1? IContentDatabase.GetContent<TContent1>(ContentKey key) where TContent1 : class
        {
            AssertType<TContent1>();
            var value = GetContent(key);

            if (value is TContent1 valueT1)
            {
                return valueT1;
            }
            return null;
        }
        
        void IContentDatabase.AddContent<TContent1>(ContentKey key, TContent1 value)
        {
            if (IsLocked)
            {
                throw new DatabaseLockedException();
            }

            AssertType<TContent1>();

            if (value is TContent valueT)
            {
                AddContent(key, valueT);
                return;
            }
            throw new UnsupportedContentTypeException(value.GetType(), new[] { typeof(TContent) });
        }

        bool IContentDatabase.TryAddContent<TContent1>(ContentKey key, TContent1 value)
        {
            if (IsLocked)
            {
                throw new DatabaseLockedException();
            }

            AssertType<TContent1>();

            if (value is TContent valueT)
            {
                return TryAddContent(key, valueT);
            }
            throw new UnsupportedContentTypeException(value.GetType(), new[] { typeof(TContent) });
        }

        static void AssertType(Type type)
        {
            if (type != typeof(TContent))
            {
                throw new UnsupportedContentTypeException(type, new[] { typeof(TContent) });
            }
        }

        static void AssertType<TContent1>() where TContent1 : class
        {
            AssertType(typeof(TContent1));
        }
    }
}
