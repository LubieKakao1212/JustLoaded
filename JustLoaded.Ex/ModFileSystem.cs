using JustLoaded.Filesystem;

namespace JustLoaded.Ex;

public class ModFileSystem(IFilesystem filesystem) {

    public IFilesystem Filesystem { get; } = filesystem;

}