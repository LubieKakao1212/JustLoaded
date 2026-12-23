using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content
{
    // TODO Database refresh callback
    /// <summary>
    /// A reference to an entry from an <see cref="IContentDatabase"/>
    /// </summary>
    /// <typeparam name="TContent">Type of content fetched by this reference</typeparam>
    public struct DatabaseReference<TContent> where TContent : class {
        /// <summary>
        /// Returns a value this reference points to or null if the database does not contain the specified key
        /// </summary>
        public TContent? Value => AssertValue();

        public ContentKey Key { get; }

        public IContentDatabase Database { get; }

        private TContent? _value = null;

        /// <param name="contentKey">The key of the content entry in <paramref name="database"/></param>
        /// <param name="database">The database containing the referenced content</param>
        /// <exception cref="ArgumentNullException">when <paramref name="database"/> is null</exception>
        /// <exception cref="UnsupportedContentTypeException">when <paramref name="database"/> does not support <typeparamref name="TContent"/></exception>
        public DatabaseReference(in ContentKey contentKey, IContentDatabase database) {
            if (database is null) {
                throw new ArgumentNullException(nameof(database));
            }
            if (!database.IsTypeSupported(typeof(TContent))) {
                throw new UnsupportedContentTypeException(typeof(TContent), database.SupportedContentTypes);
            }

            this.Key = contentKey;
            this.Database = database;
        }

        /// <summary>
        /// Creates a <see cref="DatabaseReference{TContent}"/> by resolving the target database from <paramref name="masterDatabase"/>
        /// </summary>
        /// <param name="masterDatabase">The master database used to resolve the target database</param>
        /// <param name="contentKey">The key of the content entry in the target database</param>
        /// <param name="databaseKey">When null, the main database for <typeparamref name="TContent"/> will be used</param>
        /// <exception cref="ArgumentNullException">when <paramref name="masterDatabase"/> is null</exception>
        /// <exception cref="KeyNotFoundException">when requested database could not be found</exception>
        /// <exception cref="UnsupportedContentTypeException">when requested database does not support <typeparamref name="TContent"/></exception>
        public static DatabaseReference<TContent> Make(IMasterDatabase masterDatabase, in ContentKey contentKey, in ContentKey? databaseKey = null) {
            if (masterDatabase is null) {
                throw new ArgumentNullException(nameof(masterDatabase));
            }

            var database = masterDatabase.GetDatabase<TContent>(databaseKey);
            return new DatabaseReference<TContent>(contentKey, database);
        }

        private TContent? AssertValue()
        {
            if (_value != null)
            {
                return _value;
            }

            if (Database == null)
            {
                throw new InvalidOperationException("DatabaseReference was not initialized with a database.");
            }

            return _value = Database.GetContent<TContent>(Key);
        }
    }
}
