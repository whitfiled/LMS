/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 *
 * This software and its associated source code, documentation, and other
 * materials are private and proprietary property of the copyright holder.
 * No permission or license is granted to use, copy, modify, publish,
 * distribute, sublicense, sell, or create derivative works without prior
 * written permission.
 */

using Contracts.Workflows;
using Contracts.Validation;
using Domain.Grading;
using Domain.Validation;

namespace Application.Workflows;

public sealed class GradeSubmissionWorkflow(
    ISubmissionWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<GradeSubmissionResponse>> ExecuteAsync(
        GradeSubmissionRequest request,
        CancellationToken cancellationToken)
    {
        var requestValidation = WorkflowRequestValidator.PositiveIdentifier(request.SubmissionId, "Submission");

        if (!requestValidation.IsValid)
            return WorkflowResult<GradeSubmissionResponse>.DomainRejected(requestValidation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<GradeSubmissionResponse>.Forbidden("A trusted current user is required.");

        var target = await repository.FindSubmissionForGradingAsync(request.SubmissionId, cancellationToken);

        if (target is null)
            return WorkflowResult<GradeSubmissionResponse>.NotFound("Submission was not found.");

        if (target.Course is null)
            return WorkflowResult<GradeSubmissionResponse>.DomainRejected(["Submission course is required."]);

        var courseId = target.Course.Id > 0 ? target.Course.Id : target.Assignment.ContextId;
        var assignmentId = target.Assignment.Id > 0 ? target.Assignment.Id : target.Submission.AssignmentId;

        if (!await authorization.CanGradeSubmissionAsync(courseId, assignmentId, request.SubmissionId, cancellationToken))
            return WorkflowResult<GradeSubmissionResponse>.Forbidden("The current user cannot grade this submission.");

        var result = SubmissionGradingService.Grade(
            target.Submission,
            target.Assignment,
            new DomainActor(DomainCapability.Grade),
            request.Score,
            request.Grade,
            request.Feedback,
            timeProvider.GetUtcNow());

        if (!result.IsValid)
            return WorkflowResult<GradeSubmissionResponse>.DomainRejected(result.Errors);

        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<GradeSubmissionResponse>.Success(
            new GradeSubmissionResponse(request.SubmissionId, target.Submission.GradedAt!.Value));
    }
}
