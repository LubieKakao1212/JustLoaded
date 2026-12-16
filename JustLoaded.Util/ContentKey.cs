using System.Diagnostics.CodeAnalysis;

namespace JustLoaded.Util; 
public readonly struct ContentKey : IEquatable<ContentKey> {
    public readonly string source;

    public readonly string path;

    public readonly int hash;

    public ContentKey(string source, string path) {
        this.source = source;
        this.path = path;
        hash = ComputeHash(source, path);
    }

    public ContentKey(string key) {
        string[] split = key.Split(':');
        source = split[0];
        path = split[1];
        hash = ComputeHash(source, path);
    }

    public override readonly bool Equals([NotNullWhen(true)] object? obj) {
        return obj is ContentKey id && Equals(id);
    }

    public readonly bool Equals(ContentKey other) {
        return hash == other.hash && source.Equals(other.source) && path.Equals(other.path);
    }

    public override readonly int GetHashCode() {
        return hash;
    }

    public static bool operator ==(ContentKey left, ContentKey right) {
        return left.Equals(right);
    }

    public static bool operator !=(ContentKey left, ContentKey right) {
        return !(left == right);
    }

    public override readonly string ToString() {
        return source + ":" + path;
    }

    private static int ComputeHash(string source, string id) {
        return HashCode.Combine(source.GetHashCode(), id.GetHashCode());
    }
}
