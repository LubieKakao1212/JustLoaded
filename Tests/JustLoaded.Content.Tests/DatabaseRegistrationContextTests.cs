using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Util;

namespace JustLoaded.Content.Tests;

public abstract class DatabaseRegistrationContextTests {

    protected readonly IMasterDatabase master = new MasterDatabase();
    protected IDatabaseRegistrationContext Context => master;

    protected static readonly ContentKey KeyMain = new("mod", "items-main");
    protected static readonly ContentKey KeySecond = new("mod", "items-second");
    protected static readonly ContentKey KeyThird = new("mod", "items-third");
    protected static readonly ContentKey KeyOther = new("mod", "other");
    protected static readonly ContentKey CoreDbKey = new("core", "database");

    public static IEnumerable<ITheoryDataRow> RegisterTestItemDelegates => [
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase>>(
            (ctx, key, flag) => ctx.CreateDatabase<TestItem>(key, flag)) { Label = "CreateDatabase<T>" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase>>(
            (ctx, key, flag) => {
                var db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase(key, db, flag);
                return db;
            }) { Label = "RegisterDatabase<T>(ContentDatabase<T>)" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase>>(
            (ctx, key, flag) => {
                IContentDatabase db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase<TestItem>(key, db, flag);
                return db;
            }) { Label = "RegisterDatabase<T>(IContentDatabase)" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase>>(
            (ctx, key, flag) => {
                IContentDatabase db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase(key, typeof(TestItem), db, flag);
                return db;
            }) { Label = "RegisterDatabase(Type, IContentDatabase)" }
    ];

    public static IEnumerable<ITheoryDataRow> RegisterDefaultFlagDelegates => [
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, IContentDatabase>>(
            (ctx, key) => ctx.CreateDatabase<TestItem>(key)) { Label = "CreateDatabase<T>(default)" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, IContentDatabase>>(
            (ctx, key) => {
                var db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase(key, db);
                return db;
            }) { Label = "RegisterDatabase<T>(ContentDatabase<T>, default)" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, IContentDatabase>>(
            (ctx, key) => {
                IContentDatabase db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase<TestItem>(key, db);
                return db;
            }) { Label = "RegisterDatabase<T>(IContentDatabase, default)" },
        new TheoryDataRow<Func<IDatabaseRegistrationContext, ContentKey, IContentDatabase>>(
            (ctx, key) => {
                IContentDatabase db = new ContentDatabase<TestItem>();
                ctx.RegisterDatabase(key, typeof(TestItem), db);
                return db;
            }) { Label = "RegisterDatabase(Type, IContentDatabase, default)" }
    ];

    public static IEnumerable<ITheoryDataRow> AllRegistrationFlags => [
        new TheoryDataRow<DBRegistrationType>(DBRegistrationType.Any) { Label = "Any" },
        new TheoryDataRow<DBRegistrationType>(DBRegistrationType.Main) { Label = "Main" },
        new TheoryDataRow<DBRegistrationType>(DBRegistrationType.Secondary) { Label = "Secondary" }
    ];

    public class FlagHandling : DatabaseRegistrationContextTests {

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void MainRegistersKeyAndContentType(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var db = register(Context, KeyMain, DBRegistrationType.Main);

            Assert.Same(db, master.GetContent(KeyMain));
            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(db, master.GetDatabase<TestItem>());
            Assert.Same(db, master.GetDatabase<TestItem>(KeyMain));
        }

        [Fact]
        public void MainWithNullTypeThrowsAndDoesNotRegisterKey() {
            var db = new ContentDatabase<TestItem>();

            Assert.Throws<ContentRegistrationException>(() =>
                Context.RegisterDatabase(KeyMain, null, db, DBRegistrationType.Main));

            Assert.Null(master.GetContent(KeyMain));
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void SecondaryRegistersKeyOnlyWithoutSettingMain(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var db = register(Context, KeySecond, DBRegistrationType.Secondary);

            Assert.Same(db, master.GetContent(KeySecond));
            Assert.Null(master.KeyByContentType<TestItem>());
            Assert.Same(db, master.GetDatabase<TestItem>(KeySecond));
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void SecondaryDoesNotOverwriteExistingMain(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var mainDb = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var secDb = register(Context, KeySecond, DBRegistrationType.Secondary);

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(mainDb, master.GetDatabase<TestItem>());
            Assert.Same(secDb, master.GetContent(KeySecond));
            Assert.Same(secDb, master.GetDatabase<TestItem>(KeySecond));
        }

        [Fact]
        public void SecondaryCanBeRegisteredBeforeMainAndMultipleSecondariesAllowed() {
            var sec1 = Context.CreateDatabase<TestItem>(KeySecond, DBRegistrationType.Secondary);
            var sec2 = Context.CreateDatabase<TestItem>(KeyThird, DBRegistrationType.Secondary);

            Assert.Null(master.KeyByContentType<TestItem>());

            var mainDb = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(mainDb, master.GetDatabase<TestItem>());
            Assert.Same(sec1, master.GetDatabase<TestItem>(KeySecond));
            Assert.Same(sec2, master.GetDatabase<TestItem>(KeyThird));
        }

        [Fact]
        public void SecondaryWithNullTypeSucceeds() {
            var db = new ContentDatabase<TestItem>();

            Context.RegisterDatabase(KeySecond, null, db, DBRegistrationType.Secondary);

            Assert.Same(db, master.GetContent(KeySecond));
            Assert.Same(db, master.GetDatabase<TestItem>(KeySecond));
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void AnySetsMainWhenNoMainExists(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var db = register(Context, KeyMain, DBRegistrationType.Any);

            Assert.Same(db, master.GetContent(KeyMain));
            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(db, master.GetDatabase<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void AnySetsMainEvenIfSecondaryAlreadyExists(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var secDb = Context.CreateDatabase<TestItem>(KeySecond, DBRegistrationType.Secondary);
            var anyDb = register(Context, KeyMain, DBRegistrationType.Any);

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(anyDb, master.GetDatabase<TestItem>());
            Assert.Same(secDb, master.GetDatabase<TestItem>(KeySecond));
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void AnyFallsBackToSecondaryWhenMainAlreadyExists(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var mainDb = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var fallbackDb = register(Context, KeySecond, DBRegistrationType.Any);

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(mainDb, master.GetDatabase<TestItem>());
            Assert.Same(fallbackDb, master.GetContent(KeySecond));
            Assert.Same(fallbackDb, master.GetDatabase<TestItem>(KeySecond));
        }

        [Theory]
        [MemberData(nameof(RegisterDefaultFlagDelegates))]
        public void DefaultRegistrationTypeBehavesAsAny(
            Func<IDatabaseRegistrationContext, ContentKey, IContentDatabase> register) {
            var firstDb = register(Context, KeyMain);
            var secondDb = register(Context, KeySecond);

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(firstDb, master.GetDatabase<TestItem>());
            Assert.Same(secondDb, master.GetContent(KeySecond));
            Assert.Same(secondDb, master.GetDatabase<TestItem>(KeySecond));
        }

        [Fact]
        public void AnyWithNullTypeRegistersAsSecondary() {
            var db = new ContentDatabase<TestItem>();

            Context.RegisterDatabase(KeySecond, null, db, DBRegistrationType.Any);

            Assert.Same(db, master.GetContent(KeySecond));
            Assert.Same(db, master.GetDatabase<TestItem>(KeySecond));
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Fact]
        public void CreateDatabaseReturnsRegisteredFunctionalInstance() {
            var created = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            var itemKey = new ContentKey("mod", "sword");
            var item = new TestItem("Sword");

            created.AddContent(itemKey, item);

            var fetchedDb = master.GetDatabase<TestItem>(KeyMain);
            Assert.Same(created, fetchedDb);
            Assert.Same(item, fetchedDb.GetContent<TestItem>(itemKey));
        }
    }

    public class KeyDuplication : DatabaseRegistrationContextTests {

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void DuplicateKeyWithSameTypeThrowsForAllFlags(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var existing = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            foreach (var flag in new[] { DBRegistrationType.Any, DBRegistrationType.Main, DBRegistrationType.Secondary }) {
                Assert.Throws<ContentRegistrationException>(() => register(Context, KeyMain, flag));
            }

            Assert.Same(existing, master.GetContent(KeyMain));
            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void DuplicateKeyWithDifferentTypeThrowsAndDoesNotRegisterNewType(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var existingOther = Context.CreateDatabase<OtherItem>(KeyOther, DBRegistrationType.Main);

            foreach (var flag in new[] { DBRegistrationType.Any, DBRegistrationType.Main, DBRegistrationType.Secondary }) {
                Assert.Throws<ContentRegistrationException>(() => register(Context, KeyOther, flag));
            }

            Assert.Same(existingOther, master.GetContent(KeyOther));
            Assert.Equal(KeyOther, master.KeyByContentType<OtherItem>());
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(AllRegistrationFlags))]
        public void DuplicateKeyWithNullTypeThrows(DBRegistrationType flag) {
            var existing = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Secondary);
            var duplicate = new ContentDatabase<OtherItem>();

            Assert.Throws<ContentRegistrationException>(() =>
                Context.RegisterDatabase(KeyMain, null, duplicate, flag));

            Assert.Same(existing, master.GetContent(KeyMain));
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void DuplicateKeyAgainstCoreDatabaseThrows(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            foreach (var flag in new[] { DBRegistrationType.Any, DBRegistrationType.Main, DBRegistrationType.Secondary }) {
                Assert.Throws<ContentRegistrationException>(() => register(Context, CoreDbKey, flag));
            }

            Assert.Same(master, master.GetContent(CoreDbKey));
            Assert.Null(master.KeyByContentType<TestItem>());
        }
    }

    public class ContentTypeDuplication : DatabaseRegistrationContextTests {

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void DuplicateTypeWithMainThrowsWhenMainRegisteredViaMain(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var existing = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);

            Assert.Throws<ContentRegistrationException>(() =>
                register(Context, KeySecond, DBRegistrationType.Main));

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(existing, master.GetDatabase<TestItem>());
            Assert.Null(master.GetContent(KeySecond));
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void DuplicateTypeWithMainThrowsWhenMainRegisteredViaAny(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var existing = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Any);

            Assert.Throws<ContentRegistrationException>(() =>
                register(Context, KeySecond, DBRegistrationType.Main));

            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
            Assert.Same(existing, master.GetDatabase<TestItem>());
            Assert.Null(master.GetContent(KeySecond));
        }

        [Fact]
        public void DuplicateTypeAgainstSelfRegisteredMasterDatabase() {
            var extraDb = new ContentDatabase<IContentDatabase>();
            var extraKey1 = new ContentKey("mod", "extra-dbs-1");
            var extraKey2 = new ContentKey("mod", "extra-dbs-2");

            // Main must fail because core:database is already Main for IContentDatabase
            Assert.Throws<ContentRegistrationException>(() =>
                Context.RegisterDatabase(extraKey1, extraDb, DBRegistrationType.Main));
            Assert.Null(master.GetContent(extraKey1));
            Assert.Equal(CoreDbKey, master.KeyByContentType<IContentDatabase>());

            // Any falls back to Secondary
            Context.RegisterDatabase(extraKey1, extraDb, DBRegistrationType.Any);
            Assert.Same(extraDb, master.GetContent(extraKey1));
            Assert.Equal(CoreDbKey, master.KeyByContentType<IContentDatabase>());

            // Secondary succeeds
            var extraDb2 = new ContentDatabase<IContentDatabase>();
            Context.RegisterDatabase(extraKey2, extraDb2, DBRegistrationType.Secondary);
            Assert.Same(extraDb2, master.GetContent(extraKey2));
            Assert.Equal(CoreDbKey, master.KeyByContentType<IContentDatabase>());
        }
    }

    public class UnsupportedContentType : DatabaseRegistrationContextTests {

        [Theory]
        [MemberData(nameof(AllRegistrationFlags))]
        public void GenericRegisterWithMismatchedTypeThrowsAndLeavesStateClean(DBRegistrationType flag) {
            IContentDatabase db = new ContentDatabase<TestItem>();

            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase<OtherItem>(KeyOther, db, flag));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase<object>(KeyOther, db, flag));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase<DerivedTestItem>(KeyOther, db, flag));

            Assert.Null(master.GetContent(KeyOther));
            Assert.Null(master.KeyByContentType<OtherItem>());
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(AllRegistrationFlags))]
        public void NonGenericRegisterWithMismatchedTypeThrowsAndLeavesStateClean(DBRegistrationType flag) {
            IContentDatabase db = new ContentDatabase<TestItem>();

            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase(KeyOther, typeof(OtherItem), db, flag));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase(KeyOther, typeof(object), db, flag));
            Assert.Throws<UnsupportedContentTypeException>(() =>
                Context.RegisterDatabase(KeyOther, typeof(DerivedTestItem), db, flag));

            Assert.Null(master.GetContent(KeyOther));
            Assert.Null(master.KeyByContentType<OtherItem>());
            Assert.Null(master.KeyByContentType<TestItem>());
        }
    }

    public class LockBehavior : DatabaseRegistrationContextTests {

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void RegisterBeforeLockSucceeds(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var db = register(Context, KeyMain, DBRegistrationType.Any);

            Assert.Same(db, master.GetContent(KeyMain));
            Assert.Equal(KeyMain, master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void RegisterAfterLockThrowsForAllFlags(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            master.Lock();

            foreach (var flag in new[] { DBRegistrationType.Any, DBRegistrationType.Main, DBRegistrationType.Secondary }) {
                Assert.Throws<DatabaseLockedException>(() => register(Context, KeyMain, flag));
            }

            Assert.Null(master.GetContent(KeyMain));
            Assert.Null(master.KeyByContentType<TestItem>());
        }

        [Theory]
        [MemberData(nameof(RegisterTestItemDelegates))]
        public void RegisterDuplicateKeyAfterLockThrowsDatabaseLockedException(
            Func<IDatabaseRegistrationContext, ContentKey, DBRegistrationType, IContentDatabase> register) {
            var existing = Context.CreateDatabase<TestItem>(KeyMain, DBRegistrationType.Main);
            master.Lock();

            foreach (var flag in new[] { DBRegistrationType.Any, DBRegistrationType.Main, DBRegistrationType.Secondary }) {
                Assert.Throws<DatabaseLockedException>(() => register(Context, KeyMain, flag));
            }

            Assert.Same(existing, master.GetContent(KeyMain));
        }

        [Theory]
        [MemberData(nameof(AllRegistrationFlags))]
        public void RegisterWithNullTypeAfterLockThrowsDatabaseLockedException(DBRegistrationType flag) {
            master.Lock();
            var db = new ContentDatabase<TestItem>();

            Assert.Throws<DatabaseLockedException>(() =>
                Context.RegisterDatabase(KeySecond, null, db, flag));

            Assert.Null(master.GetContent(KeySecond));
        }
    }
}
