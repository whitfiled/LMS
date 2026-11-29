using Domain.Accounts;
using Domain.Users;

namespace Domain.Rubrics;

public class RubricAssessment
{
    public long Id { get; private set; }
    public long RubricId { get; set; }
    public long? RubricAssociationId { get; set; }
    public long? UserId { get; set; }
    public long? AssessorId { get; set; }
    public long ArtifactId { get; set; }
    public string ArtifactType { get; set; } = string.Empty;
    public int? ArtifactAttempt { get; set; }
    public string AssessmentType { get; set; } = string.Empty;
    public double? Score { get; set; }
    public bool HidePoints { get; set; } = false;
    public string? Data { get; set; }
    public long? RootAccountId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Rubric Rubric { get; set; } = null!;
    public RubricAssociation? RubricAssociation { get; set; }
    public User? User { get; set; }
    public User? Assessor { get; set; }
    public Account? RootAccount { get; set; }
}
