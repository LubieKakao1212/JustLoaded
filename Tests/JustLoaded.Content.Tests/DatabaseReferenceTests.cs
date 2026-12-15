using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Tests;

public abstract class DatabaseReferenceTests {

    protected static readonly ContentKey ItemKey = new("mod", "item");
    protected static readonly ContentKey MissingItemKey = new("mod", "missing-item");
    protected static readonly ContentKey MainDbKey = new("mod", "items-main");
    protected static readonly ContentKey SecondaryDbKey = new("mod", "items-secondary");
    protected static readonly ContentKey OtherDbKey = new("mod", "other-db");
    protected static readonly ContentKey MissingDbKey = new("mod", "missing-db");

    public class Construction : DatabaseReferenceTests {

        [Fact]
        public void StoresKeyAndDatabase() {
            var db = new ContentDatabase<TestItem>();

            var reference = new DatabaseReference<TestItem>(ItemKey, db);

            Assert.Equal(ItemKey, reference.Key);
            Assert.Same(db, reference.Database);
        }

        [Fact]
        public void ThrowsArgumentNullExceptionWhenDatabaseIsNull() {
            Assert.Throws<ArgumentNullException>(() => new DatabaseReference<TestItem>(ItemKey, null!));
        }

        [Fact]
        public void ThrowsUnsupportedContentTypeExceptionWhenDatabaseDoesNotSupportType() {
            Assert.Throws<UnsupportedContentTypeException>(() =>
                new DatabaseReference<TestItem>(ItemKey, new ContentDatabase<OtherItem>()));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                new DatabaseReference<TestItem>(ItemKey, new ContentDatabase<object>()));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                new DatabaseReference<TestItem>(ItemKey, new ContentDatabase<DerivedTestItem>()));
        }

        [Fact]
        public void DefaultStructThrowsInvalidOperationExceptionOnValueAccess() {
            var reference = default(DatabaseReference<TestItem>);

            Assert.Throws<InvalidOperationException>(() => _ = reference.Value);
        }
    }

    public class ValueResolution : DatabaseReferenceTests {

        [Fact]
        public void ReturnsExistingContent() {
            var db = new ContentDatabase<TestItem>();
            var item = new TestItem("sword");
            db.AddContent(ItemKey, item);

            var reference = new DatabaseReference<TestItem>(ItemKey, db);

            Assert.Same(item, reference.Value);
        }

        [Fact]
        public void ReturnsDerivedContentRegisteredUnderBaseType() {
            var db = new ContentDatabase<TestItem>();
            var derived = new DerivedTestItem("magic-sword");
            db.AddContent(ItemKey, derived);

            var reference = new DatabaseReference<TestItem>(ItemKey, db);

            Assert.Same(derived, reference.Value);
        }

        [Fact]
        public void ReturnsNullWhenKeyNotPresent() {
            var db = new ContentDatabase<TestItem>();
            var reference = new DatabaseReference<TestItem>(MissingItemKey, db);

            Assert.Null(reference.Value);
        }

        [Fact]
        public void ResolvesLazilyWhenContentIsAddedAfterReferenceCreation() {
            var db = new ContentDatabase<TestItem>();
            var reference = new DatabaseReference<TestItem>(ItemKey, db);

            Assert.Null(reference.Value);

            var item = new TestItem("added-later");
            db.AddContent(ItemKey, item);

            Assert.Same(item, reference.Value);
        }

        [Fact]
        public void CachesResolvedNonNullValue() {
            var spyDb = new CountingContentDatabase<TestItem>();
            var item = new TestItem("cached");
            spyDb.AddContent(ItemKey, item);

            var reference = new DatabaseReference<TestItem>(ItemKey, spyDb);

            Assert.Equal(0, spyDb.GetContentCalls);
            Assert.Same(item, reference.Value);
            Assert.Same(item, reference.Value);
            Assert.Equal(1, spyDb.GetContentCalls);
        }

        [Fact]
        public void WorksAfterDatabaseIsLocked() {
            var db = new ContentDatabase<TestItem>();
            var item = new TestItem("locked-item");
            db.AddContent(ItemKey, item);
            db.Lock();

            var existingRef = new DatabaseReference<TestItem>(ItemKey, db);
            var missingRef = new DatabaseReference<TestItem>(MissingItemKey, db);

            Assert.Same(item, existingRef.Value);
            Assert.Null(missingRef.Value);
        }

        private sealed class CountingContentDatabase<TContent> : ContentDatabase<TContent> where TContent : class {
            public int GetContentCalls { get; private set; }

            public override TContent? GetContent(ContentKey key) {
                GetContentCalls++;
                return base.GetContent(key);
            }
        }
    }

    public class Make : DatabaseReferenceTests {

        private readonly IMasterDatabase master = new MasterDatabase();

        [Fact]
        public void ThrowsArgumentNullExceptionWhenMasterDatabaseIsNull() {
            Assert.Throws<ArgumentNullException>(() =>
                DatabaseReference<TestItem>.Make(null!, ItemKey));
            Assert.Throws<ArgumentNullException>(() =>
                DatabaseReference<TestItem>.Make(null!, ItemKey, MainDbKey));
        }

        [Fact]
        public void ResolvesMainDatabaseWhenDatabaseKeyIsOmittedOrNull() {
            var mainDb = master.CreateDatabase<TestItem>(MainDbKey, DBRegistrationType.Main);
            var item = new TestItem("from-main");
            mainDb.AddContent(ItemKey, item);

            var refDefault = DatabaseReference<TestItem>.Make(master, ItemKey);
            var refExplicitNull = DatabaseReference<TestItem>.Make(master, ItemKey, null);

            Assert.Equal(ItemKey, refDefault.Key);
            Assert.Same(mainDb, refDefault.Database);
            Assert.Same(item, refDefault.Value);

            Assert.Equal(ItemKey, refExplicitNull.Key);
            Assert.Same(mainDb, refExplicitNull.Database);
            Assert.Same(item, refExplicitNull.Value);
        }

        [Fact]
        public void ResolvesSpecificDatabaseWhenDatabaseKeyIsProvided() {
            var mainDb = master.CreateDatabase<TestItem>(MainDbKey, DBRegistrationType.Main);
            var secDb = master.CreateDatabase<TestItem>(SecondaryDbKey, DBRegistrationType.Secondary);
            var mainItem = new TestItem("from-main");
            var secItem = new TestItem("from-secondary");
            mainDb.AddContent(ItemKey, mainItem);
            secDb.AddContent(ItemKey, secItem);

            var mainRef = DatabaseReference<TestItem>.Make(master, ItemKey, MainDbKey);
            var secRef = DatabaseReference<TestItem>.Make(master, ItemKey, SecondaryDbKey);

            Assert.Same(mainDb, mainRef.Database);
            Assert.Same(mainItem, mainRef.Value);

            Assert.Same(secDb, secRef.Database);
            Assert.Same(secItem, secRef.Value);
        }

        [Fact]
        public void ResolvesSecondaryDatabaseRegisteredWithNullType() {
            var secDb = new ContentDatabase<TestItem>();
            var item = new TestItem("from-null-type-sec");
            secDb.AddContent(ItemKey, item);
            master.RegisterDatabase(SecondaryDbKey, null, secDb, DBRegistrationType.Secondary);

            var reference = DatabaseReference<TestItem>.Make(master, ItemKey, SecondaryDbKey);

            Assert.Equal(ItemKey, reference.Key);
            Assert.Same(secDb, reference.Database);
            Assert.Same(item, reference.Value);
        }

        [Fact]
        public void ThrowsKeyNotFoundExceptionWhenNoMainDatabaseExists() {
            Assert.Throws<KeyNotFoundException>(() =>
                DatabaseReference<TestItem>.Make(master, ItemKey));

            master.CreateDatabase<TestItem>(SecondaryDbKey, DBRegistrationType.Secondary);

            Assert.Throws<KeyNotFoundException>(() =>
                DatabaseReference<TestItem>.Make(master, ItemKey));
        }

        [Fact]
        public void ThrowsKeyNotFoundExceptionWhenSpecifiedDatabaseKeyDoesNotExist() {
            master.CreateDatabase<TestItem>(MainDbKey, DBRegistrationType.Main);

            Assert.Throws<KeyNotFoundException>(() =>
                DatabaseReference<TestItem>.Make(master, ItemKey, MissingDbKey));
        }

        [Fact]
        public void ThrowsUnsupportedContentTypeExceptionWhenSpecifiedDatabaseHasWrongType() {
            master.CreateDatabase<OtherItem>(OtherDbKey, DBRegistrationType.Main);

            Assert.Throws<UnsupportedContentTypeException>(() =>
                DatabaseReference<TestItem>.Make(master, ItemKey, OtherDbKey));
        }

        [Fact]
        public void WorksWhenMasterDatabaseIsLocked() {
            var mainDb = master.CreateDatabase<TestItem>(MainDbKey, DBRegistrationType.Main);
            var item = new TestItem("locked-master-item");
            mainDb.AddContent(ItemKey, item);
            master.Lock();

            var reference = DatabaseReference<TestItem>.Make(master, ItemKey);

            Assert.Same(mainDb, reference.Database);
            Assert.Same(item, reference.Value);
        }
    }
}
