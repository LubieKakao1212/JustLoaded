using JustLoaded.Content.Database;
using JustLoaded.Core;
using JustLoaded.Core.Loading;
using JustLoaded.Logger;
using JustLoaded.Serialization;
using JustLoaded.Serialization.Tree;
using JustLoaded.Util;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace JustLoaded.Ex.Phases;

/// <summary>
/// # After: ParseTrees -> RegisterDefs, RegisterDb
/// </summary>
public class LoadDefsPhase(IDeserializer? deserializer, bool verbose) : ILoadingPhase {

    public void Load(ModLoaderSystem modLoader) {
        var mdb = modLoader.GetRequiredAttachment<IMasterDatabase>();
        var logger = modLoader.GetAttachment<ILogger>();

        var deser = deserializer ?? modLoader.GetRequiredAttachment<IDeserializer>();
        
        var defsDb = mdb.GetDatabase<RegisteredDef>();
        foreach (var defEntry in defsDb.GetContentEntries<RegisteredDef>()) {
            var treeDb = mdb.GetDatabase(new ContentKey(defEntry.Key.source, "data/" + defEntry.Key.path), typeof(ITreeNode)); //TODO Remove magic

            var defType = defEntry.Value.defType;
            var cdb = mdb.GetDatabase(null, defType);

            logger?.Info($"Loading defs of {defType}");
            foreach (var treeEntry in treeDb.GetContentEntries<ITreeNode>()) {
                var parser = EnumeratorParser.FromTree(treeEntry.Value);
                
                try { //Potworked
                    var content = deser.Deserialize(parser, defType);
                    if (content == null) {
                        // logger?.Info($"{treeEntry.Key} -> Failed");
                        logger?.Warning($"{treeEntry.Key} -> null");
                        continue;
                    }
                    cdb.AddContent(treeEntry.Key, defType, content);
                    if (verbose) {
                        logger?.Info($"{treeEntry.Key} -> Loaded");
                    }
                }
                catch (Exception exception) { //TODO better error handling
                    logger?.Info($"{treeEntry.Key} -> Errored");
                    logger?.Error(exception.ToString());
                }
            }
        }
    }
}