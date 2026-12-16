namespace JustLoaded.Logger;

public class StreamLogModule(FileStream stream) : ILogModule, IDisposable {

    private readonly StreamWriter _file = new(stream);

    public void ProcessMessage(string message, LogLevel level, LogFilter filter) {
        _file.WriteLine(message.StampMessage(level));
        _file.Flush();
    }

    public void Dispose() {
        _file.Dispose();
    }
}