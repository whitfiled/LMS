using Domain.Accounts;
using Domain.Content;
using Domain.Courses;

namespace Domain.Outcomes;

public class LearningOutcome
{
    public long Id { get; private set; }
    public long? ContextId { get; set; }
    public string? ContextType { get; set; }
    public string? ContextCode { get; set; }
    public long[]? RootAccountIds { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? DisplayName { get; set; }
    public string? VendorGuid { get; set; }
    public string? MigrationId { get; set; }
    public string? CalculationMethod { get; set; }
    public short? CalculationInt { get; set; }
    public string? Data { get; set; }
    public long? OutcomeImportId { get; set; }
    public long? CopiedFromOutcomeId { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public LearningOutcomeWorkflowState WorkflowState { get; set; } = LearningOutcomeWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? ContextAccount { get; set; }
    public Course? ContextCourse { get; set; }
    public LearningOutcome? CopiedFromOutcome { get; set; }
    public ICollection<LearningOutcome> ClonedOutcomes { get; } = new List<LearningOutcome>();
    public ICollection<LearningOutcomeResult> LearningOutcomeResults { get; } = new List<LearningOutcomeResult>();
    public ICollection<ContentTag> Alignments { get; } = new List<ContentTag>();
}
