using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using JustLoaded.Content;
using JustLoaded.Content.Database;
using JustLoaded.Content.Database.Exceptions;
using JustLoaded.Core;
using JustLoaded.Core.Loading;
using JustLoaded.Core.Reflect;
using JustLoaded.Logger;
using JustLoaded.Util;

namespace JustLoaded.Loading;

public class RegisterContentLoadingPhase : ILoadingPhase {
    
    public void Load(ModLoaderSystem modLoader) {
        var masterDb = modLoader.GetRequiredAttachment<IMasterDatabase>();
        var mods = modLoader.Mods;

        var logger = modLoader.GetAttachment<ILogger>();
        
        //I don't like this code
        foreach (var mod in mods.Reverse() /*Reversing the order so mods which are last have most priority in filling the databases*/) {
            var modId = mod.Metadata.ModId;
            
            foreach (var assembly in mod.Assemblies) {
                foreach (var container in assembly.GetModTypeByAttribute<ContentContainerAttribute>(modId)) {
                    RuntimeHelpers.RunClassConstructor(container.TypeHandle);
                    foreach (var field in container.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)) {
                        var attrib = field.GetCustomAttribute<RegisterContentAttribute>();
                        if (attrib == null) {
                            continue;
                        }
                        var dbId = attrib.databaseId;
                        var contentType = field.FieldType;
                        ContentKey? dbKey = dbId == null ? null : ToKey(dbId, modId);
                        IContentDatabase db;
                        try {
                            db = masterDb.GetDatabase(dbKey, contentType);
                        }
                        catch (KeyNotFoundException) {
                            logger?.Error($"Could not find database for automatic registration for { field }");
                            continue;
                        }
                        catch (UnsupportedContentTypeException) {
                            logger?.Error($"Database does not support content type { contentType } for automatic registration of { field }");
                            continue;
                        }
                            
                        var id = attrib.id;
                        id ??= FieldNameToId(field.Name);
                        var key = ToKey(id, modId);
                        var value = field.GetValue(null);
                        if (value == null) {
                            logger?.Error($"Could not register a null value from field { field }");
                            continue;
                        }
                            
                        var result = db.TryAddContent(key, contentType, value);
                        if (!result) {
                            logger?.Error($"Could not register value for key { key }");
                            continue;
                        }
                    }
                }
            }
        }
    }
    
    private static string FieldNameToId(string fieldName) {
        var builder = new StringBuilder(fieldName.Length);
        for(int i=0; i<fieldName.Length; i++) {
            var current = fieldName[i];
            if (current == '_') {
                current = '-';
            }
            builder.Append(char.ToLower(current));
            if (i >= fieldName.Length - 1) continue;
            if (char.IsLower(current) && char.IsUpper(fieldName[i + 1])) {
                builder.Append('-');   
            }
        }

        return builder.ToString();
    }

    private static ContentKey ToKey(string id, string modId) {
        if (id.IndexOf(':') != -1) {
            return new ContentKey(id);
        }
        return new ContentKey(modId, id);
    }
}