using Domain.Accounts;

namespace Domain.Outcomes;

public class LearningOutcomeQuestionResult
{
    public long Id { get; private set; }
    public long? LearningOutcomeResultId { get; set; }
    public long? LearningOutcomeId { get; set; }
    public long? AssociatedAssetId { get; set; }
    public string? AssociatedAssetType { get; set; }
    public long? RootAccountId { get; set; }
    public string? Title { get; set; }
    public double? Score { get; set; }
    public double? Possible { get; set; }
    public double? Percent { get; set; }
    public double? OriginalScore { get; set; }
    public double? OriginalPossible { get; set; }
    public bool? Mastery { get; set; }
    public bool? OriginalMastery { get; set; }
    public int? Attempt { get; set; }
    public DateTimeOffset? AssessedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public LearningOutcomeResult? LearningOutcomeResult { get; set; }
    public LearningOutcome? LearningOutcome { get; set; }
    public Account? RootAccount { get; set; }
}
