using Domain.Accounts;
using Domain.Users;

namespace Domain.Modules;

public class ContextModuleProgression
{
    public long Id { get; private set; }
    public long ContextModuleId { get; set; }
    public long UserId { get; set; }
    public long? RootAccountId { get; set; }
    public bool? Collapsed { get; set; }
    public bool? Current { get; set; }
    public int? CurrentPosition { get; set; }
    public int LockVersion { get; set; } = 0;
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset? EvaluatedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ContextModuleProgressionWorkflowState WorkflowState { get; set; } = ContextModuleProgressionWorkflowState.Locked;
    public ContextModule ContextModule { get; set; } = null!;
    public User User { get; set; } = null!;
    public Account? RootAccount { get; set; }
    public ICollection<ModuleCompletionRequirement> RequirementsMet { get; } = new List<ModuleCompletionRequirement>();
    public ICollection<ModuleIncompleteRequirement> IncompleteRequirements { get; } = new List<ModuleIncompleteRequirement>();
}
