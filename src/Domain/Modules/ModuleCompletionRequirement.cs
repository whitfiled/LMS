namespace Domain.Modules;

public class ModuleCompletionRequirement
{
    public long Id { get; private set; }
    public string Type { get; set; } = "must_complete";
    public double? MinScore { get; set; }
    public double? MinPercentage { get; set; }

    public ModuleCompletionRequirement() { }

    public ModuleCompletionRequirement(long moduleItemId, string type)
    {
        Id = moduleItemId;
        Type = type;
    }
}
