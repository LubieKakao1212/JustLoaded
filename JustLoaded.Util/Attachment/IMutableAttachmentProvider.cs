namespace JustLoaded.Util.Attachment;

public interface IMutableAttachmentProvider<out TSelf> : IAttachmentProvider {

    public TSelf AddAttachment<T>(T attachment) where T : class;

    public T GetOrAddAttachment<T>(Func<T> constructor) where T : class;

}