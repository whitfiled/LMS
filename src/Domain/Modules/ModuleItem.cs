namespace Domain.Modules;

public class ModuleItem
{
    public long Id { get; private set; }
    public long ContextModuleId { get; set; }
    public long? ContentId { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string? Title { get; set; }
    public int? Position { get; set; }
    public bool? CompletionRequired { get; set; }
    public ContextModule? ContextModule { get; set; }

    public ModuleItem() { }

    public ModuleItem(long id, string contentType, int? position = null)
    {
        Id = id;
        ContentType = contentType;
        Position = position;
    }
}
