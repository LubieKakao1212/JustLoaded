using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Tests;

public abstract class MasterDatabaseTests {

    protected readonly IMasterDatabase master = new MasterDatabase();

    protected static readonly ContentKey CoreDbKey = new("core", "database");
    protected static readonly ContentKey KeyMain = new("mod", "items-main");
    protected static readonly ContentKey KeySec1 = new("mod", "items-sec-1");
    protected static readonly ContentKey KeySec2 = new("mod", "items-sec-2");
    protected static readonly ContentKey KeyOther = new("mod", "other");
    protected static readonly ContentKey KeyMissing = new("mod", "missing");

    public static IEnumerable<ITheoryDataRow> KeyByContentTypeTestItemDelegates => [
        new TheoryDataRow<Func<IMasterDatabase, ContentKey?>>(
            m => m.KeyByContentType<TestItem>()) { Label = "KeyByContentType<T>()" },
        new TheoryDataRow<Func<IMasterDatabase, ContentKey?>>(
            m => m.KeyByContentType(typeof(TestItem))) { Label = "KeyByContentType(Type)" }
    ];

    public static IEnumerable<ITheoryDataRow> GetDatabaseByTypeDelegates => [
        new TheoryDataRow<Func<IMasterDatabase, IContentDatabase>>(
            m => m.GetDatabase<TestItem>()) { Label = "GetDatabase<T>()" },
        new TheoryDataRow<Func<IMasterDatabase, IContentDatabase>>(
            m => m.GetDatabase<TestItem>(null)) { Label = "GetDatabase<T>(null)" },
        new TheoryDataRow<Func<IMasterDatabase, IContentDatabase>>(
            m => m.GetDatabase(null, typeof(TestItem))) { Label = "GetDatabase(null, Type)" }
    ];

    public static IEnumerable<ITheoryDataRow> GetDatabaseByKeyDelegates => [
        new TheoryDataRow<Func<IMasterDatabase, ContentKey, IContentDatabase>>(
            (m, key) => m.GetDatabase<TestItem>(key)) { Label = "GetDatabase<T>(key)" },
        new TheoryDataRow<Func<IMasterDatabase, ContentKey, IContentDatabase>>(
            (m, key) => m.GetDatabase(key, typeof(TestItem))) { Label = "GetDatabase(key, Type)" }
    ];

    public class Initialization : MasterDatabaseTests {

        [Fact]
        public void SelfRegistersUnderCoreDatabaseKey() {
            Assert.Same(master, master.GetContent(CoreDbKey));
            Assert.Contains(CoreDbKey, master.ContentKeys);
        }

        [Fact]
        public void SelfRegistersAsMainForIContentDatabase() {
            Assert.Equal(CoreDbKey, master.KeyByContentType<IContentDatabase>());
            Assert.Equal(CoreDbKey, master.KeyByContentType(typeof(IContentDatabase)));

            Assert.Same(master, master.GetDatabase<IContentDatabase>());
            Assert.Same(master, master.GetDatabase<IContentDatabase>(null));
            Assert.Same(master, master.GetDatabase<IContentDatabase>(CoreDbKey));
            Assert.Same(master, master.GetDatabase(null, typeof(IContentDatabase)));
            Assert.Same(master, master.GetDatabase(CoreDbKey, typeof(IContentDatabase)));
        }

        [Fact]
        public void IsNotLockedInitially() {
            Assert.False(master.IsLocked);
        }
    }

    public class KeyByContentType : MasterDatabaseTests {

        [Theory]
        [MemberData(nameof(KeyByContentTypeTestItemDelegates))]
        public void ReturnsNullWhenUnregistered(Func<IMasterDatabase, ContentKey?> getKey) {
            Assert.Null(getKey(master));
        }

        [Theory]
        [MemberData(nameof(KeyByContentTypeTestItemDelegates))]
        public void ReturnsNullWhenOnlySecondaryRegistered(Func<IMasterDatabase, ContentKey?> getKey) {
            master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);
            master.CreateDatabase<TestItem>(KeySec2, DBRegistrationType.Secondary);

            Assert.Null(getKey(master));
        }

        [Theory]
        [MemberData(nameof(KeyByContentTypeTestItemDelegates))]
        public void ReturnsMainKeyWhenRegisteredViaMain(Func<IMasterDatabase, ContentKey?> getKey) {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Equal(KeyMain, getKey(master));
        }

        [Theory]
        [MemberData(nameof(KeyByContentTypeTestItemDelegates))]
        public void ReturnsMainKeyWhenRegisteredViaAnyAndIgnoresSubsequentAnyOrSecondary(
            Func<IMasterDatabase, ContentKey?> getKey) {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Any);
            master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Any);
            master.CreateDatabase<TestItem>(KeySec2, DBRegistrationType.Secondary);

            Assert.Equal(KeyMain, getKey(master));
        }

        [Theory]
        [MemberData(nameof(KeyByContentTypeTestItemDelegates))]
        public void WorksAfterLock(Func<IMasterDatabase, ContentKey?> getKey) {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            master.Lock();

            Assert.Equal(KeyMain, getKey(master));
            Assert.Null(master.KeyByContentType<OtherItem>());
            Assert.Null(master.KeyByContentType(typeof(OtherItem)));
        }

        [Fact]
        public void DoesNotMatchDerivedOrBaseTypes() {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Null(master.KeyByContentType<DerivedTestItem>());
            Assert.Null(master.KeyByContentType(typeof(DerivedTestItem)));
            Assert.Null(master.KeyByContentType<object>());
            Assert.Null(master.KeyByContentType(typeof(object)));
        }
    }

    public class GetDatabase : MasterDatabaseTests {

        [Theory]
        [MemberData(nameof(GetDatabaseByTypeDelegates))]
        public void ByTypeReturnsMainDatabase(Func<IMasterDatabase, IContentDatabase> getDb) {
            var db = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Same(db, getDb(master));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByTypeDelegates))]
        public void ByTypeThrowsKeyNotFoundWhenUnregistered(Func<IMasterDatabase, IContentDatabase> getDb) {
            Assert.Throws<KeyNotFoundException>(() => getDb(master));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByTypeDelegates))]
        public void ByTypeThrowsKeyNotFoundWhenOnlySecondaryExists(Func<IMasterDatabase, IContentDatabase> getDb) {
            master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);

            Assert.Throws<KeyNotFoundException>(() => getDb(master));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByKeyDelegates))]
        public void ByKeyReturnsMainDatabase(Func<IMasterDatabase, ContentKey, IContentDatabase> getDb) {
            var db = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Same(db, getDb(master, KeyMain));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByKeyDelegates))]
        public void ByKeyReturnsSecondaryDatabase(Func<IMasterDatabase, ContentKey, IContentDatabase> getDb) {
            var secDb = master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);

            Assert.Same(secDb, getDb(master, KeySec1));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByKeyDelegates))]
        public void ByKeyReturnsSecondaryRegisteredWithNullType(Func<IMasterDatabase, ContentKey, IContentDatabase> getDb) {
            var secDb = new ContentDatabase<TestItem>();
            master.RegisterDatabase(KeySec1, null, secDb, DBRegistrationType.Secondary);

            Assert.Same(secDb, getDb(master, KeySec1));
        }

        [Theory]
        [MemberData(nameof(GetDatabaseByKeyDelegates))]
        public void ByKeyThrowsKeyNotFoundWhenKeyMissing(Func<IMasterDatabase, ContentKey, IContentDatabase> getDb) {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Throws<KeyNotFoundException>(() => getDb(master, KeyMissing));
        }

        [Fact]
        public void ByKeyThrowsUnsupportedContentTypeWhenDatabaseDoesNotSupportRequestedType() {
            master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);

            foreach (var key in new[] { KeyMain, KeySec1 }) {
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase<OtherItem>(key));
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase(key, typeof(OtherItem)));
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase<object>(key));
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase(key, typeof(object)));
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase<DerivedTestItem>(key));
                Assert.Throws<UnsupportedContentTypeException>(() => master.GetDatabase(key, typeof(DerivedTestItem)));
            }
        }

        [Fact]
        public void MainAndMultipleSecondaryDatabasesCoexistIndependently() {
            var mainDb = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var sec1Db = master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);
            var sec2Db = master.CreateDatabase<TestItem>(KeySec2, DBRegistrationType.Any);

            var itemKey = new ContentKey("mod", "shared-id");
            var mainItem = new TestItem("from-main");
            var sec1Item = new TestItem("from-sec-1");
            var sec2Item = new TestItem("from-sec-2");

            mainDb.AddContent(itemKey, mainItem);
            sec1Db.AddContent(itemKey, sec1Item);
            sec2Db.AddContent(itemKey, sec2Item);

            Assert.Same(mainDb, master.GetDatabase<TestItem>());
            Assert.Same(mainDb, master.GetDatabase<TestItem>(null));
            Assert.Same(mainDb, master.GetDatabase(null, typeof(TestItem)));
            Assert.Same(mainDb, master.GetDatabase<TestItem>(KeyMain));
            Assert.Same(sec1Db, master.GetDatabase<TestItem>(KeySec1));
            Assert.Same(sec2Db, master.GetDatabase<TestItem>(KeySec2));

            Assert.Same(mainItem, master.GetDatabase<TestItem>().GetContent<TestItem>(itemKey));
            Assert.Same(sec1Item, master.GetDatabase<TestItem>(KeySec1).GetContent<TestItem>(itemKey));
            Assert.Same(sec2Item, master.GetDatabase<TestItem>(KeySec2).GetContent<TestItem>(itemKey));
        }

        [Fact]
        public void GetDatabaseWorksAfterLock() {
            var mainDb = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var secDb = master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);
            master.Lock();

            Assert.Same(mainDb, master.GetDatabase<TestItem>());
            Assert.Same(mainDb, master.GetDatabase<TestItem>(KeyMain));
            Assert.Same(secDb, master.GetDatabase<TestItem>(KeySec1));
            Assert.Same(secDb, master.GetDatabase(KeySec1, typeof(TestItem)));
            Assert.Throws<KeyNotFoundException>(() => master.GetDatabase<OtherItem>());
            Assert.Throws<KeyNotFoundException>(() => master.GetDatabase<TestItem>(KeyMissing));
        }
    }

    public class ContentDatabaseBehavior : MasterDatabaseTests {

        [Fact]
        public void DirectAddContentAllowsMultipleDatabasesWithoutAffectingMainMappings() {
            var db1 = new ContentDatabase<TestItem>();
            var db2 = new ContentDatabase<OtherItem>();

            master.AddContent(KeyMain, db1);
            master.AddContent(KeyOther, db2);

            Assert.Same(db1, master.GetContent(KeyMain));
            Assert.Same(db2, master.GetContent(KeyOther));
            Assert.Same(db1, master.GetDatabase<TestItem>(KeyMain));
            Assert.Same(db2, master.GetDatabase<OtherItem>(KeyOther));
            Assert.Equal(CoreDbKey, master.KeyByContentType<IContentDatabase>());
            Assert.Null(master.KeyByContentType<TestItem>());
            Assert.Null(master.KeyByContentType<OtherItem>());
        }

        [Fact]
        public void DirectTryAddContentAllowsMultipleDatabasesAndRejectsDuplicateKey() {
            var db1 = new ContentDatabase<TestItem>();
            var db2 = new ContentDatabase<OtherItem>();
            var dup = new ContentDatabase<TestItem>();

            Assert.True(master.TryAddContent(KeyMain, db1));
            Assert.True(master.TryAddContent(KeyOther, db2));
            Assert.False(master.TryAddContent(KeyMain, dup));
            Assert.False(master.TryAddContent(CoreDbKey, dup));

            Assert.Same(db1, master.GetContent(KeyMain));
            Assert.Same(db2, master.GetContent(KeyOther));
            Assert.Same(master, master.GetContent(CoreDbKey));
        }

        [Fact]
        public void DirectAddContentDuplicateKeyThrowsArgumentException() {
            var db1 = new ContentDatabase<TestItem>();
            var db2 = new ContentDatabase<TestItem>();

            master.AddContent(KeyMain, db1);

            Assert.Throws<ArgumentException>(() => master.AddContent(KeyMain, db2));
            Assert.Throws<ArgumentException>(() => master.AddContent(CoreDbKey, db2));
            Assert.Same(db1, master.GetContent(KeyMain));
            Assert.Same(master, master.GetContent(CoreDbKey));
        }

        [Fact]
        public void ContentCollectionsIncludeSelfAndAllRegisteredDatabases() {
            var mainDb = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var secDb = master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);

            Assert.Equal(3, master.ContentKeys.Count());
            Assert.Contains(CoreDbKey, master.ContentKeys);
            Assert.Contains(KeyMain, master.ContentKeys);
            Assert.Contains(KeySec1, master.ContentKeys);

            Assert.Equal(3, master.ContentValues.Count());
            Assert.Contains(master, master.ContentValues);
            Assert.Contains(mainDb, master.ContentValues);
            Assert.Contains(secDb, master.ContentValues);

            Assert.Equal(3, master.ContentEntries.Count());
            Assert.Contains(new KeyValuePair<ContentKey, IContentDatabase>(CoreDbKey, master), master.ContentEntries);
            Assert.Contains(new KeyValuePair<ContentKey, IContentDatabase>(KeyMain, mainDb), master.ContentEntries);
            Assert.Contains(new KeyValuePair<ContentKey, IContentDatabase>(KeySec1, secDb), master.ContentEntries);
        }

        [Fact]
        public void ContentAddedEventFiresOnDatabaseRegistration() {
            var added = new List<(ContentKey Key, IContentDatabase Db)>();
            master.ContentAdded += (ContentKey key, ref IContentDatabase db) => added.Add((key, db));

            var mainDb = master.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var secDb = master.CreateDatabase<TestItem>(KeySec1, DBRegistrationType.Secondary);

            Assert.Equal(2, added.Count);
            Assert.Equal(KeyMain, added[0].Key);
            Assert.Same(mainDb, added[0].Db);
            Assert.Equal(KeySec1, added[1].Key);
            Assert.Same(secDb, added[1].Db);
        }

        [Fact]
        public void LockRaisesEventAndBlocksDirectAdds() {
            var locked = false;
            master.Locked += () => locked = true;

            master.Lock();

            Assert.True(master.IsLocked);
            Assert.True(locked);
            Assert.Throws<DatabaseLockedException>(() => master.AddContent(KeyMain, new ContentDatabase<TestItem>()));
            Assert.Throws<DatabaseLockedException>(() => master.TryAddContent(KeyMain, new ContentDatabase<TestItem>()));
        }
    }
}
