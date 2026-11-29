using Domain.Accounts;
using Domain.Users;

namespace Domain.Rubrics;

public class Rubric
{
    public long Id { get; private set; }
    public long ContextId { get; set; }
    public string ContextType { get; set; } = string.Empty;
    public long? RootAccountId { get; set; }
    public long? UserId { get; set; }
    public long? RubricId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ContextCode { get; set; }
    public string? MigrationId { get; set; }
    public string? Data { get; set; }
    public double? PointsPossible { get; set; }
    public bool? Reusable { get; set; } = false;
    public bool? ReadOnly { get; set; } = false;
    public bool? Public { get; set; } = false;
    public bool? FreeFormCriterionComments { get; set; }
    public bool? HideScoreTotal { get; set; }
    public bool HidePoints { get; set; } = false;
    public string RatingOrder { get; set; } = "descending";
    public string ButtonDisplay { get; set; } = "numeric";
    public int? AssociationCount { get; set; } = 0;
    public RubricWorkflowState WorkflowState { get; set; } = RubricWorkflowState.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Account? RootAccount { get; set; }
    public User? User { get; set; }
    public Rubric? SourceRubric { get; set; }
    public ICollection<RubricAssociation> RubricAssociations { get; } = new List<RubricAssociation>();
    public ICollection<RubricCriterion> RubricCriteria { get; } = new List<RubricCriterion>();
}
