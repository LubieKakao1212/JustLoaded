namespace JustLoaded.Content.Tests;

public class TestItem(string name) {
    public string Name { get; } = name;
}

public class DerivedTestItem(string name) : TestItem(name);

public class OtherItem(int value) {
    public int Value { get; } = value;
}
