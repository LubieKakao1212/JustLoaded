using System.Reflection;
using JustLoaded.Content.Database;
using JustLoaded.Core;
using JustLoaded.Core.Loading;
using JustLoaded.Core.Reflect;
using JustLoaded.Ex.Attributes;
using JustLoaded.Util;

namespace JustLoaded.Ex.Phases;

/// <summary>
/// #Creates Db&lt;RedisteredDef&gt; as core:defs <br/>
/// </summary>
public class RegisterDefsPhase : ILoadingPhase {
    
    public void Load(ModLoaderSystem modLoader) {
        var mdb = modLoader.GetRequiredAttachment<IMasterDatabase>();
        var defsDb = mdb.GetDatabase<RegisteredDef>() ?? throw new ApplicationException("Ex error");
        
        foreach (var (modid, defType) in modLoader.GetAllModTypesByAttribute<DefAttribute>()) {
            var attr = defType.GetCustomAttribute<DefAttribute>()!;
            defsDb.AddContent(new ContentKey(modid, attr.Identifier), new RegisteredDef(defType));
        }
    }
}

public class RegisteredDef(Type defType) {
    public readonly Type defType = defType;
}