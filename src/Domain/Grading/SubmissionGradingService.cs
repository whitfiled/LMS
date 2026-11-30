using Domain.Assignments;
using Domain.Submissions;
using Domain.Validation;

namespace Domain.Grading;

public static class SubmissionGradingService
{
    public static DomainValidationResult Submit(Submission submission, AbstractAssignment assignment, DomainActor actor, DateTimeOffset now)
    {
        if (!actor.Has(DomainCapability.Submit))
            return DomainValidationResult.Failure(["The actor cannot submit work."]);
        if (submission.WorkflowState == SubmissionWorkflowState.Deleted)
            return DomainValidationResult.Failure(["Deleted submissions cannot be resubmitted."]);

        var errors = GradingValidation.ValidateAssignment(assignment).Errors
            .Concat(GradingValidation.ValidateSubmissionOwnership(submission, assignment).Errors).ToList();
        if (assignment.WorkflowState != AssignmentWorkflowState.Published)
            errors.Add("Submissions require a published assignment.");
        if (assignment.UnlockAt.HasValue && now < assignment.UnlockAt.Value)
            errors.Add("The assignment is not yet available.");
        if (assignment.LockAt.HasValue && now >= assignment.LockAt.Value)
            errors.Add("The assignment is no longer accepting submissions.");

        var nextAttempt = (submission.Attempt ?? 0) + 1;
        if (!GradingValidation.IsAttemptAllowed(assignment.AllowedAttempts, submission.ExtraAttempts, nextAttempt))
            errors.Add("The allowed submission-attempt limit has been reached.");
        if (errors.Count > 0)
            return DomainValidationResult.Failure(errors);

        submission.AcceptAttempt(nextAttempt, now);
        return DomainValidationResult.Success();
    }

    public static DomainValidationResult Grade(Submission submission, AbstractAssignment assignment, DomainActor actor, double? score, string? grade, DateTimeOffset now)
    {
        if (!actor.Has(DomainCapability.Grade))
            return DomainValidationResult.Failure(["The actor cannot grade submissions."]);
        if (score.HasValue && !double.IsFinite(score.Value))
            return DomainValidationResult.Failure(["Submission scores must be finite."]);
        var assignmentResult = GradingValidation.ValidateAssignment(assignment);
        if (!assignmentResult.IsValid)
            return assignmentResult;
        var ownershipResult = GradingValidation.ValidateSubmissionOwnership(submission, assignment);
        if (!ownershipResult.IsValid)
            return ownershipResult;
        if (assignment.GradingType == "not_graded" && (score.HasValue || !string.IsNullOrWhiteSpace(grade)))
            return DomainValidationResult.Failure(["Not-graded assignments cannot receive a grade."]);
        if (submission.WorkflowState == SubmissionWorkflowState.Deleted)
            return DomainValidationResult.Failure(["Deleted submissions cannot be graded."]);
        if (submission.WorkflowState == SubmissionWorkflowState.Unsubmitted && !IsOfflineOrMissing(assignment, submission))
            return DomainValidationResult.Failure(["Only submitted work can be graded."]);
        submission.AcceptGrade(score, grade, null, now);
        return DomainValidationResult.Success();
    }

    public static DomainValidationResult Grade(Submission submission, AbstractAssignment assignment, DomainActor actor, double? score, string? grade, string? feedback, DateTimeOffset now)
    {
        var result = Grade(submission, assignment, actor, score, grade, now);
        if (!result.IsValid)
            return result;

        submission.SetFeedback(feedback, now);
        return DomainValidationResult.Success();
    }

    public static DomainValidationResult PostGrade(Submission submission, DomainActor actor, DateTimeOffset now)
    {
        if (!actor.Has(DomainCapability.PostGrades))
            return DomainValidationResult.Failure(["The actor cannot post grades."]);
        if (submission.Score.HasValue && !double.IsFinite(submission.Score.Value))
            return DomainValidationResult.Failure(["Stored submission scores must be finite before posting."]);
        if (submission.WorkflowState != SubmissionWorkflowState.Graded)
            return DomainValidationResult.Failure(["Only graded submissions can be posted."]);
        submission.PublishGrade(now);
        return DomainValidationResult.Success();
    }

    private static bool IsOfflineOrMissing(AbstractAssignment assignment, Submission submission) =>
        submission.SubmissionType is "missing" or "on_paper" or "offline" ||
        assignment.SubmissionTypes.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Any(type => type is "on_paper" or "offline");
}
