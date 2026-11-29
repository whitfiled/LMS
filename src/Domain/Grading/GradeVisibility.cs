using Domain.Submissions;
using Domain.Validation;

namespace Domain.Grading;

public sealed record GradeVisibilityResult(
    string? Grade,
    double? Score,
    string? Feedback,
    bool IsPublished);

public sealed record ScoreVisibilityResult(
    double? CurrentScore,
    double? FinalScore,
    double? CurrentPoints,
    double? FinalPoints,
    bool IncludesUnposted);

public static class GradeVisibility
{
    public static GradeVisibilityResult GetStudentView(Submission submission, DomainActor actor, string? feedback = null)
    {
        if (!actor.Has(DomainCapability.ViewPublishedGrades) || submission.PostedAt is null)
        {
            return new GradeVisibilityResult(null, null, null, false);
        }

        return new GradeVisibilityResult(submission.PublishedGrade, submission.PublishedScore, feedback, true);
    }

    public static DomainValidationResult ValidateUnpublishedView(DomainActor actor) =>
        actor.Has(DomainCapability.ViewUnpublishedGrades)
            ? DomainValidationResult.Success()
            : DomainValidationResult.Failure(["The actor cannot view unpublished grades."]);

    public static ScoreVisibilityResult GetScoreView(Score score, DomainActor actor, bool studentView)
    {
        if (studentView || !actor.Has(DomainCapability.ViewUnpublishedGrades))
        {
            return new ScoreVisibilityResult(score.CurrentScore, score.FinalScore, score.CurrentPoints, score.FinalPoints, false);
        }

        return new ScoreVisibilityResult(
            score.UnpostedCurrentScore,
            score.UnpostedFinalScore,
            score.UnpostedCurrentPoints,
            score.UnpostedFinalPoints,
            true);
    }
}
