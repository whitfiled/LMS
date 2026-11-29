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

        var errors = GradingValidation.ValidateAssignment(assignment).Errors
            .Concat(GradingValidation.ValidateSubmissionOwnership(submission, assignment).Errors).ToList();
        if (assignment.WorkflowState != AssignmentWorkflowState.Published)
            errors.Add("Submissions require a published assignment.");
        if (assignment.UnlockAt.HasValue && now < assignment.UnlockAt.Value)
            errors.Add("The assignment is not yet available.");
        if (assignment.LockAt.HasValue && now >= assignment.LockAt.Value)
            errors.Add("The assignment is no longer accepting submissions.");

        var nextAttempt = (submission.Attempt ?? 0) + 1;
        if (!GradingValidation.IsAttemptAllowed(assignment.AllowedAttempts, nextAttempt))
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
        var assignmentResult = GradingValidation.ValidateAssignment(assignment);
        if (!assignmentResult.IsValid)
            return assignmentResult;
        if (assignment.GradingType == "not_graded" && (score.HasValue || !string.IsNullOrWhiteSpace(grade)))
            return DomainValidationResult.Failure(["Not-graded assignments cannot receive a grade."]);
        if (submission.WorkflowState == SubmissionWorkflowState.Deleted)
            return DomainValidationResult.Failure(["Deleted submissions cannot be graded."]);
        if (submission.WorkflowState == SubmissionWorkflowState.Unsubmitted)
            return DomainValidationResult.Failure(["Only submitted work can be graded."]);
        submission.AcceptGrade(score, grade, now);
        return DomainValidationResult.Success();
    }

    public static DomainValidationResult PostGrade(Submission submission, DomainActor actor, DateTimeOffset now)
    {
        if (!actor.Has(DomainCapability.PostGrades))
            return DomainValidationResult.Failure(["The actor cannot post grades."]);
        if (submission.WorkflowState != SubmissionWorkflowState.Graded)
            return DomainValidationResult.Failure(["Only graded submissions can be posted."]);
        submission.PublishGrade(now);
        return DomainValidationResult.Success();
    }
}
