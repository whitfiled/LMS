using Domain.Accounts;
using Domain.Grading;

namespace Domain.Assignments;

public class AssignmentGroup
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public string? Name { get; set; }
    public string? DefaultAssignmentName { get; set; }
    public string? Rules { get; set; }
    public int? Position { get; set; }
    public string? AssignmentWeightingScheme { get; set; }
    public double? GroupWeight { get; set; }
    public string? ContextCode { get; set; }
    public string? MigrationId { get; set; }
    public string? SisSourceId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public AssignmentGroupWorkflowState WorkflowState { get; set; } = AssignmentGroupWorkflowState.Available;
    public Account? RootAccount { get; set; }
    public ICollection<Assignment> Assignments { get; } = new List<Assignment>();
    public ICollection<Score> Scores { get; } = new List<Score>();
}
