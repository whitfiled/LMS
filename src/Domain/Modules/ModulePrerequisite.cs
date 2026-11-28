namespace Domain.Modules;

public class ModulePrerequisite
{
    public long Id { get; set; }
    public string Type { get; set; } = "context_module";
    public string Name { get; set; } = string.Empty;
}
