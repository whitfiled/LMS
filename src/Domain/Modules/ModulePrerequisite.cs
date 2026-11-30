namespace Domain.Modules;

public class ModulePrerequisite
{
    public long Id { get; private set; }
    public long PrerequisiteModuleId { get; set; }
    public string Type { get; set; } = "context_module";
    public string Name { get; set; } = string.Empty;

    public ModulePrerequisite() { }

    public ModulePrerequisite(long id, long prerequisiteModuleId, string name = "")
    {
        Id = id;
        PrerequisiteModuleId = prerequisiteModuleId;
        Name = name;
    }
}
