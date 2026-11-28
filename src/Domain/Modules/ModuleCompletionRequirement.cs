namespace Domain.Modules;

public class ModuleCompletionRequirement
{
    public long Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public double? MinScore { get; set; }
    public double? MinPercentage { get; set; }
}
