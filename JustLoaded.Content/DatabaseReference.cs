using JustLoaded.Util;
using JustLoaded.Content.Database;

namespace JustLoaded.Content;
// TODO Database refresh callback
/// <summary>
/// A reference to an entry from a <see cref="ContentDatabase{TContent}"/>
/// </summary>
/// <typeparam name="TContent">Type of content this reference relates to</typeparam>
/// <param name="contentKey"></param>
/// <param name="databaseKey">When null a default database for <typeparamref name="TContent"/> will be used</param>
/// <param name="key"></param>
/// <param name="masterDatabase"></param>
public struct DatabaseReference<TContent>(in BoundContentKey<TContent> key, IMasterDatabase? masterDatabase = null) where TContent : class {
    /// <summary>
    /// Renturns a value this reference points to or null if given database does not contein specified value
    /// </summary>
    /// <exception cref="ApplicationException">when requested datgabase could not be found</exception>
    public TContent? Value => AssertValue();

    public BoundContentKey<TContent> Key { get; } = key;

    private TContent? _value = null;
    private IContentDatabase? _database = null;

    private readonly IMasterDatabase? _masterDatabase = masterDatabase;

    public DatabaseReference(in ContentKey contentId, in ContentKey? databaseId = null, IMasterDatabase? masterDatabase = null)
        : this(BoundContentKey<TContent>.Make(contentId, databaseId), masterDatabase) { }

    private TContent? AssertValue() {
        if (_value != null) {
            return _value;
        }

        return _value = Key.FetchContent(ref _database, _masterDatabase);
    }
}
