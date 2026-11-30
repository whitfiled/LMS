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

public sealed class PostGradeWorkflow(
    ISubmissionWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<PostGradeResponse>> ExecuteAsync(
        PostGradeRequest request,
        CancellationToken cancellationToken)
    {
        var requestValidation = WorkflowRequestValidator.PositiveIdentifier(request.SubmissionId, "Submission");

        if (!requestValidation.IsValid)
            return WorkflowResult<PostGradeResponse>.DomainRejected(requestValidation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<PostGradeResponse>.Forbidden("A trusted current user is required.");

        var target = await repository.FindSubmissionForPostingAsync(request.SubmissionId, cancellationToken);

        if (target is null)
            return WorkflowResult<PostGradeResponse>.NotFound("Submission was not found.");

        var courseId = target.Course.Id > 0 ? target.Course.Id : target.Assignment.ContextId;
        var assignmentId = target.Assignment.Id > 0 ? target.Assignment.Id : target.Submission.AssignmentId;

        if (!await authorization.CanPostGradeAsync(courseId, assignmentId, request.SubmissionId, cancellationToken))
            return WorkflowResult<PostGradeResponse>.Forbidden("The current user cannot post this grade.");

        var result = SubmissionGradingService.PostGrade(
            target.Submission,
            new DomainActor(DomainCapability.PostGrades),
            timeProvider.GetUtcNow());

        if (!result.IsValid)
            return WorkflowResult<PostGradeResponse>.DomainRejected(result.Errors);

        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<PostGradeResponse>.Success(
            new PostGradeResponse(request.SubmissionId, target.Submission.PostedAt!.Value));
    }
}
