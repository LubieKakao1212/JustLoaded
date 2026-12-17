using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Tests;

public abstract class ContentDatabaseTests {

    protected readonly IContentDatabase<TestItem> database = new ContentDatabase<TestItem>();

    protected static readonly ContentKey KeyZero = new("base", "zero");
    protected static readonly ContentKey KeyOne = new("base", "one");
    protected static readonly ContentKey KeyDuplicate = new("base", "duplicate");

    public static IEnumerable<ITheoryDataRow> AddContentDelegates => [
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey, TestItem>>(
            (db, key, val) => db.AddContent(key, val)) { Label = "AddContent(key, T)" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey, TestItem>>(
            (db, key, val) => db.AddContent<TestItem>(key, val)) { Label = "IContentDatabase.AddContent<T>(key, T)" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey, TestItem>>(
            (db, key, val) => db.AddContent(key, typeof(TestItem), val)) { Label = "AddContent(key, Type, object)" }
    ];

    public static IEnumerable<ITheoryDataRow> TryAddContentDelegates => [
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool>>(
            (db, key, val) => db.TryAddContent(key, val)) { Label = "TryAddContent(key, T)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool>>(
            (db, key, val) => db.TryAddContent<TestItem>(key, val)) { Label = "IContentDatabase.TryAddContent<T>(key, T)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool>>(
            (db, key, val) => db.TryAddContent(key, typeof(TestItem), val)) { Label = "TryAddContent(key, Type, object)" }
    ];

    public static IEnumerable<ITheoryDataRow> AddContentInvalidTypeDelegates => [
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent<object>(key, new TestItem("super"))) { Label = "AddContent<object>" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent<OtherItem>(key, new OtherItem(1))) { Label = "AddContent<OtherItem>" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent<DerivedTestItem>(key, new DerivedTestItem("sub"))) { Label = "AddContent<DerivedTestItem>" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent(key, typeof(object), new TestItem("super"))) { Label = "AddContent(typeof(object), TestItem)" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent(key, typeof(OtherItem), new OtherItem(1))) { Label = "AddContent(typeof(OtherItem), OtherItem)" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent(key, typeof(DerivedTestItem), new DerivedTestItem("sub"))) { Label = "AddContent(typeof(DerivedTestItem), DerivedTestItem)" },
        new TheoryDataRow<Action<IContentDatabase<TestItem>, ContentKey>>(
            (db, key) => db.AddContent(key, typeof(TestItem), new OtherItem(1))) { Label = "AddContent(typeof(TestItem), OtherItem)" }
    ];

    public static IEnumerable<ITheoryDataRow> TryAddContentInvalidTypeDelegates => [
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent<object>(key, new TestItem("super"))) { Label = "TryAddContent<object>" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent<OtherItem>(key, new OtherItem(1))) { Label = "TryAddContent<OtherItem>" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent<DerivedTestItem>(key, new DerivedTestItem("sub"))) { Label = "TryAddContent<DerivedTestItem>" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent(key, typeof(object), new TestItem("super"))) { Label = "TryAddContent(typeof(object), TestItem)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent(key, typeof(OtherItem), new OtherItem(1))) { Label = "TryAddContent(typeof(OtherItem), OtherItem)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent(key, typeof(DerivedTestItem), new DerivedTestItem("sub"))) { Label = "TryAddContent(typeof(DerivedTestItem), DerivedTestItem)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, bool>>(
            (db, key) => db.TryAddContent(key, typeof(TestItem), new OtherItem(1))) { Label = "TryAddContent(typeof(TestItem), OtherItem)" }
    ];

    public static IEnumerable<ITheoryDataRow> GetContentDelegates => [
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, TestItem?>>(
            (db, key) => db.GetContent(key)) { Label = "GetContent(key)" },
        new TheoryDataRow<Func<IContentDatabase<TestItem>, ContentKey, TestItem?>>(
            (db, key) => ((IContentDatabase)db).GetContent<TestItem>(key)) { Label = "IContentDatabase.GetContent<T>(key)" }
    ];

    public static IEnumerable<ITheoryDataRow> GetContentInvalidTypeDelegates => [
        new TheoryDataRow<Action<IContentDatabase, ContentKey>>(
            (db, key) => db.GetContent<object>(key)) { Label = "GetContent<object>" },
        new TheoryDataRow<Action<IContentDatabase, ContentKey>>(
            (db, key) => db.GetContent<OtherItem>(key)) { Label = "GetContent<OtherItem>" },
        new TheoryDataRow<Action<IContentDatabase, ContentKey>>(
            (db, key) => db.GetContent<DerivedTestItem>(key)) { Label = "GetContent<DerivedTestItem>" }
    ];

    public class Add : ContentDatabaseTests {

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void AddContentSimple(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            var item0 = new TestItem("zero");
            var item1 = new TestItem("one");

            addContent(database, KeyZero, item0);
            addContent(database, KeyOne, item1);

            Assert.Same(item0, database.GetContent(KeyZero));
            Assert.Same(item1, database.GetContent(KeyOne));
        }

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void AddContentDerivedValueWithMatchingType(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            var derived = new DerivedTestItem("derived");

            addContent(database, KeyZero, derived);

            Assert.Same(derived, database.GetContent(KeyZero));
            Assert.Same(derived, ((IContentDatabase)database).GetContent<TestItem>(KeyZero));
        }

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void AddContentDuplicateKey(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            var original = new TestItem("original");
            var replacement = new TestItem("replacement");

            database.AddContent(KeyDuplicate, original);

            Assert.Throws<ArgumentException>(() => addContent(database, KeyDuplicate, replacement));
            Assert.Same(original, database.GetContent(KeyDuplicate));
        }

        [Theory]
        [MemberData(nameof(AddContentInvalidTypeDelegates))]
        public void AddContentInvalidType(Action<IContentDatabase<TestItem>, ContentKey> addInvalid) {
            Assert.Throws<UnsupportedContentTypeException>(() => addInvalid(database, KeyZero));
            Assert.Null(database.GetContent(KeyZero));
            Assert.Empty(database.ContentKeys);
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void TryAddContentSimple(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            var item0 = new TestItem("zero");
            var item1 = new TestItem("one");

            Assert.True(tryAddContent(database, KeyZero, item0));
            Assert.True(tryAddContent(database, KeyOne, item1));

            Assert.Same(item0, database.GetContent(KeyZero));
            Assert.Same(item1, database.GetContent(KeyOne));
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void TryAddContentDerivedValueWithMatchingType(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            var derived = new DerivedTestItem("derived");

            Assert.True(tryAddContent(database, KeyZero, derived));
            Assert.Same(derived, database.GetContent(KeyZero));
            Assert.Same(derived, ((IContentDatabase)database).GetContent<TestItem>(KeyZero));
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void TryAddContentDuplicateKey(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            var original = new TestItem("original");
            var replacement = new TestItem("replacement");

            database.AddContent(KeyDuplicate, original);

            Assert.False(tryAddContent(database, KeyDuplicate, replacement));
            Assert.Same(original, database.GetContent(KeyDuplicate));
        }

        [Theory]
        [MemberData(nameof(TryAddContentInvalidTypeDelegates))]
        public void TryAddContentInvalidType(Func<IContentDatabase<TestItem>, ContentKey, bool> tryAddInvalid) {
            Assert.Throws<UnsupportedContentTypeException>(() => tryAddInvalid(database, KeyZero));
            Assert.Null(database.GetContent(KeyZero));
            Assert.Empty(database.ContentKeys);
        }
    }

    public class Lock : ContentDatabaseTests {

        [Fact]
        public void IsNotLockedInitially() {
            Assert.False(database.IsLocked);
        }

        [Fact]
        public void LockEmpty() {
            var lockedEventRaised = false;
            database.Locked += () => lockedEventRaised = true;

            database.Lock();

            Assert.True(database.IsLocked);
            Assert.True(lockedEventRaised);
        }

        [Fact]
        public void LockNonEmptyPreservesContent() {
            var item = new TestItem("zero");
            var lockedEventRaised = false;
            database.Locked += () => lockedEventRaised = true;

            database.AddContent(KeyZero, item);
            database.Lock();

            Assert.True(database.IsLocked);
            Assert.True(lockedEventRaised);
            Assert.Same(item, database.GetContent(KeyZero));
        }

        [Fact]
        public void LockCalledMultipleTimesRemainsLocked() {
            database.Lock();
            database.Lock();

            Assert.True(database.IsLocked);
        }

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void AddAfterLock(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            database.Lock();

            Assert.Throws<DatabaseLockedException>(() => addContent(database, KeyZero, new TestItem("zero")));
            Assert.Null(database.GetContent(KeyZero));
        }

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void AddDuplicateAfterLock(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            var original = new TestItem("original");
            database.AddContent(KeyZero, original);
            database.Lock();

            Assert.Throws<DatabaseLockedException>(() => addContent(database, KeyZero, new TestItem("new")));
            Assert.Same(original, database.GetContent(KeyZero));
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void TryAddAfterLock(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            database.Lock();

            Assert.Throws<DatabaseLockedException>(() => tryAddContent(database, KeyZero, new TestItem("zero")));
            Assert.Null(database.GetContent(KeyZero));
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void TryAddDuplicateAfterLock(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            var original = new TestItem("original");
            database.AddContent(KeyZero, original);
            database.Lock();

            Assert.Throws<DatabaseLockedException>(() => tryAddContent(database, KeyZero, new TestItem("new")));
            Assert.Same(original, database.GetContent(KeyZero));
        }
    }

    public class Get : ContentDatabaseTests {

        [Theory]
        [MemberData(nameof(GetContentDelegates))]
        public void GetExisting(Func<IContentDatabase<TestItem>, ContentKey, TestItem?> getContent) {
            var item = new TestItem("zero");
            database.AddContent(KeyZero, item);

            Assert.Same(item, getContent(database, KeyZero));
        }

        [Theory]
        [MemberData(nameof(GetContentDelegates))]
        public void GetEmpty(Func<IContentDatabase<TestItem>, ContentKey, TestItem?> getContent) {
            Assert.Null(getContent(database, KeyZero));
        }

        [Theory]
        [MemberData(nameof(GetContentDelegates))]
        public void GetNotExisting(Func<IContentDatabase<TestItem>, ContentKey, TestItem?> getContent) {
            database.AddContent(KeyZero, new TestItem("zero"));

            Assert.Null(getContent(database, KeyOne));
        }

        [Theory]
        [MemberData(nameof(GetContentDelegates))]
        public void GetLockedExistingAndMissing(Func<IContentDatabase<TestItem>, ContentKey, TestItem?> getContent) {
            var item = new TestItem("zero");
            database.AddContent(KeyZero, item);
            database.Lock();

            Assert.Same(item, getContent(database, KeyZero));
            Assert.Null(getContent(database, KeyOne));
        }

        [Theory]
        [MemberData(nameof(GetContentInvalidTypeDelegates))]
        public void GetInvalidTypeWhenEmpty(Action<IContentDatabase, ContentKey> getInvalid) {
            Assert.Throws<UnsupportedContentTypeException>(() => getInvalid(database, KeyZero));
        }

        [Theory]
        [MemberData(nameof(GetContentInvalidTypeDelegates))]
        public void GetInvalidTypeWhenPopulated(Action<IContentDatabase, ContentKey> getInvalid) {
            database.AddContent(KeyZero, new DerivedTestItem("derived"));

            Assert.Throws<UnsupportedContentTypeException>(() => getInvalid(database, KeyZero));
        }
    }

    public class Callbacks : ContentDatabaseTests {

        [Theory]
        [MemberData(nameof(AddContentDelegates))]
        public void ContentAddedFiresOnAdd(Action<IContentDatabase<TestItem>, ContentKey, TestItem> addContent) {
            var events = new List<(ContentKey Key, TestItem Value)>();
            database.ContentAdded += (ContentKey k, ref TestItem v) => events.Add((k, v));

            var item = new TestItem("zero");
            addContent(database, KeyZero, item);

            var evt = Assert.Single(events);
            Assert.Equal(KeyZero, evt.Key);
            Assert.Same(item, evt.Value);
        }

        [Theory]
        [MemberData(nameof(TryAddContentDelegates))]
        public void ContentAddedFiresOnTryAdd(Func<IContentDatabase<TestItem>, ContentKey, TestItem, bool> tryAddContent) {
            var events = new List<(ContentKey Key, TestItem Value)>();
            database.ContentAdded += (ContentKey k, ref TestItem v) => events.Add((k, v));

            var item = new TestItem("zero");
            Assert.True(tryAddContent(database, KeyZero, item));

            var evt = Assert.Single(events);
            Assert.Equal(KeyZero, evt.Key);
            Assert.Same(item, evt.Value);
        }

        [Fact]
        public void RegisterContentAddedCallbackFiresOnAdd() {
            var events = new List<(ContentKey Key, TestItem Value)>();
            ((IContentDatabase)database).RegisterContentAddedCallback<TestItem>(
                (ContentKey k, ref TestItem v) => events.Add((k, v)));

            var item = new TestItem("zero");
            database.AddContent(KeyZero, item);

            var evt = Assert.Single(events);
            Assert.Equal(KeyZero, evt.Key);
            Assert.Same(item, evt.Value);
        }

        [Fact]
        public void ContentAddedDoesNotFireOnFailedAdds() {
            var item = new TestItem("zero");
            database.AddContent(KeyZero, item);

            var callCount = 0;
            database.ContentAdded += (ContentKey _, ref TestItem _) => callCount++;

            Assert.Throws<ArgumentException>(() => database.AddContent(KeyZero, new TestItem("dup")));
            Assert.False(database.TryAddContent(KeyZero, new TestItem("dup")));
            Assert.Throws<UnsupportedContentTypeException>(() => database.AddContent(KeyOne, typeof(OtherItem), new OtherItem(1)));

            database.Lock();
            Assert.Throws<DatabaseLockedException>(() => database.AddContent(KeyOne, new TestItem("locked")));
            Assert.Throws<DatabaseLockedException>(() => database.TryAddContent(KeyOne, new TestItem("locked")));

            Assert.Equal(0, callCount);
        }

        [Fact]
        public void RegisterContentAddedCallbackInvalidTypeThrows() {
            IContentDatabase untyped = database;

            Assert.Throws<UnsupportedContentTypeException>(() =>
                untyped.RegisterContentAddedCallback<object>((ContentKey _, ref object _) => { }));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                untyped.RegisterContentAddedCallback<OtherItem>((ContentKey _, ref OtherItem _) => { }));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                untyped.RegisterContentAddedCallback<DerivedTestItem>((ContentKey _, ref DerivedTestItem _) => { }));
        }
    }

    public class Inspection : ContentDatabaseTests {

        [Fact]
        public void SupportedContentTypesContainsExactType() {
            IContentDatabase untyped = database;

            Assert.Equal([typeof(TestItem)], untyped.SupportedContentTypes);
        }

        [Fact]
        public void IsTypeSupportedMatchesExactTypeOnly() {
            IContentDatabase untyped = database;

            Assert.True(untyped.IsTypeSupported(typeof(TestItem)));
            Assert.False(untyped.IsTypeSupported(typeof(object)));
            Assert.False(untyped.IsTypeSupported(typeof(OtherItem)));
            Assert.False(untyped.IsTypeSupported(typeof(DerivedTestItem)));
        }

        [Fact]
        public void EmptyCollectionsWhenNoContent() {
            IContentDatabase untyped = database;

            Assert.Empty(database.ContentKeys);
            Assert.Empty(database.ContentValues);
            Assert.Empty(database.ContentEntries);
            Assert.Empty(untyped.GetContentKeys<TestItem>());
            Assert.Empty(untyped.GetContentValues<TestItem>());
            Assert.Empty(untyped.GetContentEntries<TestItem>());
        }

        [Fact]
        public void CollectionsReturnAddedContentBeforeAndAfterLock() {
            var item0 = new TestItem("zero");
            var item1 = new TestItem("one");
            database.AddContent(KeyZero, item0);
            database.AddContent(KeyOne, item1);

            IContentDatabase untyped = database;

            AssertCollections();
            database.Lock();
            AssertCollections();

            void AssertCollections() {
                Assert.Equal(2, database.ContentKeys.Count());
                Assert.Contains(KeyZero, database.ContentKeys);
                Assert.Contains(KeyOne, database.ContentKeys);

                Assert.Equal(2, database.ContentValues.Count());
                Assert.Contains(item0, database.ContentValues);
                Assert.Contains(item1, database.ContentValues);

                Assert.Equal(2, database.ContentEntries.Count());
                Assert.Contains(new KeyValuePair<ContentKey, TestItem>(KeyZero, item0), database.ContentEntries);
                Assert.Contains(new KeyValuePair<ContentKey, TestItem>(KeyOne, item1), database.ContentEntries);

                Assert.Equal(database.ContentKeys, untyped.GetContentKeys<TestItem>());
                Assert.Equal(database.ContentValues, untyped.GetContentValues<TestItem>());
                Assert.Equal(database.ContentEntries, untyped.GetContentEntries<TestItem>());
            }
        }

        [Fact]
        public void GenericCollectionMethodsThrowForUnsupportedTypes() {
            IContentDatabase untyped = database;

            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentKeys<object>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentKeys<OtherItem>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentKeys<DerivedTestItem>());

            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentValues<object>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentValues<OtherItem>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentValues<DerivedTestItem>());

            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentEntries<object>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentEntries<OtherItem>());
            Assert.Throws<UnsupportedContentTypeException>(() => untyped.GetContentEntries<DerivedTestItem>());
        }
    }
}
