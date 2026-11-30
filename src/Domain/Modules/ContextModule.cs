using Domain.Accounts;
using Domain.Content;
using Domain.Validation;

namespace Domain.Modules;

public class ContextModule
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public string? Name { get; set; }
    public int? Position { get; set; }
    public string? MigrationId { get; set; }
    public long? ClonedItemId { get; set; }
    public bool? RequireSequentialProgress { get; set; }
    public int? RequirementCount { get; set; }
    public string? CompletionEvents { get; set; }
    public DateTimeOffset? UnlockAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ContextModuleWorkflowState WorkflowState { get; internal set; } = ContextModuleWorkflowState.Active;
    public Account? RootAccount { get; set; }
    public ICollection<ModulePrerequisite> Prerequisites { get; } = new List<ModulePrerequisite>();
    public ICollection<ModuleCompletionRequirement> CompletionRequirements { get; } = new List<ModuleCompletionRequirement>();
    public ICollection<ContentTag> ContentTags { get; } = new List<ContentTag>();
    public ICollection<ContextModuleProgression> ContextModuleProgressions { get; } = new List<ContextModuleProgression>();
    public ICollection<ModuleItem> Items { get; } = new List<ModuleItem>();

    public DomainValidationResult Validate() => ModuleBehavior.Validate(this);

    public bool TryPublish(out string error) => ModuleBehavior.TryPublish(this, out error);

    public bool TryUnpublish(out string error) => ModuleBehavior.TryUnpublish(this, out error);

    public ContextModule() { }

    public ContextModule(long id)
    {
        Id = id;
    }
}
