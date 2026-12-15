using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Database
{
    public class ContentDatabase<TContent> : IContentDatabase<TContent> where TContent : class {
        protected readonly Dictionary<ContentKey, TContent> content = new();
        
        public event Action Locked = delegate { };
        public bool IsLocked { get; private set; }

        public event IContentDatabase.ContentAddedCallback<TContent> ContentAdded = delegate { };

        public virtual IEnumerable<TContent> ContentValues => content.Values;
        public virtual IEnumerable<KeyValuePair<ContentKey, TContent>> ContentEntries => content;
        public virtual IEnumerable<ContentKey> ContentKeys => content.Keys;
        
        public virtual TContent? GetContent(ContentKey key) {
            return content.GetValueOrDefault(key);
        }

        public virtual void Lock() {
            IsLocked = true;
            Locked();
        }

        public virtual void AddContent(ContentKey key, TContent value) {
            if (!TryAddInternal(key, value)) {
                throw new ArgumentException($"Content with key {key} already exists");
            }
        }

        public virtual void AddContent(ContentKey key, Type type, object value) {
            if (IsLocked) {
                throw new DatabaseLockedException();
            }

            IContentDatabase<TContent>.AssertType(type);

            if (value is not TContent value1) {
                throw new UnsupportedContentTypeException(value.GetType(), new[] { typeof(TContent) });
            }

            AddContent(key, value1);
        }
 
        public virtual bool TryAddContent(ContentKey key, TContent value) {
            return TryAddInternal(key, value);
        }

        private bool TryAddInternal(ContentKey key, TContent value) {
            if (IsLocked) {
                throw new DatabaseLockedException();
            }

            if (!content.TryAdd(key, value)) {
                return false;
            }
            
            ContentAdded(key, ref value);
            content[key] = value;
            return true;
        }

        public virtual bool TryAddContent<TContent1>(ContentKey key, TContent1 value) where TContent1 : class {
            if (IsLocked) {
                throw new DatabaseLockedException();
            }

            IContentDatabase<TContent>.AssertType<TContent1>();

            if (value is not TContent value1) {
                throw new UnsupportedContentTypeException(value.GetType(), new[] { typeof(TContent) });
            }

            return TryAddContent(key, value1);
        }

        public virtual bool TryAddContent(ContentKey key, Type type, object value) {
            if (IsLocked) {
                throw new DatabaseLockedException();
            }

            IContentDatabase<TContent>.AssertType(type);

            if (value is not TContent value1) {
                throw new UnsupportedContentTypeException(value.GetType(), new[] { typeof(TContent) });
            }

            return TryAddContent(key, value1);
        }
    }
}
