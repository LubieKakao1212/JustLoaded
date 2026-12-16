using JustLoaded.Content.Database;
using JustLoaded.Core.Reflect;
using JustLoaded.Discovery.Reflect;
using JustLoaded.Loading;
using JustLoaded.Util;
using MultiAssembly.Game;

namespace MultiAssembly.FunMod;

[FromMod(ModId)]
[ContentContainer]
[Mod(ModId)]
public class NotSoFunMod {
    public const string ModId = "not-fun";

    [RegisterContent] public static Item item = new();
    [RegisterContent] public static Item anotherItem = new();
    [RegisterContent] public static Item fancy_item = new();
    [RegisterContent] public static Item fancy_Item = new();

    [RegisterContent] private static readonly string wrong = "dso andwao n";
}

[FromMod(NotSoFunMod.ModId)]
public class RegisterDb : IDatabaseRegisterer {

    public void RegisterDatabases(IDatabaseRegistrationContext context) {
        context.CreateDatabase<Item>(new ContentKey(NotSoFunMod.ModId, "item"));
    }

}
