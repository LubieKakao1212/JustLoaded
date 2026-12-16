namespace JustLoaded.Util.Attachment;

public interface IAttachmentProvider {

    public T? GetAttachment<T>() where T : class;

    public T GetRequiredAttachment<T>() where T : class;

    public bool HasAttachment<T>() where T : class;
}