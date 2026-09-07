using JustLoaded.Content.Database;
using JustLoaded.Core;
using JustLoaded.Core.Loading;
using JustLoaded.Filesystem;
using JustLoaded.Serialization;
using JustLoaded.Serialization.Tree;
using JustLoaded.Util;

namespace JustLoaded.Ex.Phases;

/// <summary>
/// # Requires: MFS, Db&lt;RedisteredDef&gt;
/// # After: RegisterDefsPhase
/// #
/// </summary>
/// <param name="parser"></param>
/// <param name="fileExtension"></param>
public class ParseTreesPhase(ITreeParser parser, string fileExtension) : ILoadingPhase {
    
    public void Load(ModLoaderSystem modLoader) {
        var mdb = modLoader.GetRequiredAttachment<IMasterDatabase>();
        var mfs = modLoader.GetRequiredAttachment<ModFileSystem>();
        var defsDb = mdb.GetDatabase<RegisteredDef>() ?? throw new ApplicationException("Ex error");
        
        // var treeDb = mdb.GetByContentType<ITreeNode>() ?? throw new ApplicationException("Ex error");
        var domains = mfs.Filesystem.ListPaths(".".AsPath()).ToArray();
        
        foreach (var entry in defsDb.GetContentEntries<RegisteredDef>()) {
            var treeDb = mdb.CreateDatabase<ITreeNode>(new ContentKey(entry.Key.source, "data/"+entry.Key.path), DBRegistrationType.Secondary); //TODO think about db names, remove magic
            
            var defDir = entry.Key.path;
            
            foreach (var domainPath in domains) {
                //TODO may not work
                var domain = domainPath.Filename;
                var fullPath = domainPath.Join(defDir);

                foreach (var filePath in mfs.Filesystem.ListFiles(fullPath, $"*.{fileExtension}", true)) {
                    using var file = mfs.Filesystem.OpenFile(filePath) ?? throw new NullReferenceException(); // TODO make less angry
                    var tree = parser.ParseTree(file);

                    var subPath = filePath.RelativeTo(fullPath).ToString();
                    subPath = subPath.Substring(0, subPath.Length - (1 + fileExtension.Length));
                    
                    treeDb.AddContent(new ContentKey(domain, subPath), tree);
                }
            }
        }
        
    }
}