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
using Domain.Grading;
using Domain.Submissions;
using Domain.Validation;

namespace Application.Workflows;

public sealed class SubmitAssignmentWorkWorkflow(
    ISubmissionWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<SubmitAssignmentWorkResponse>> ExecuteAsync(
        SubmitAssignmentWorkRequest request,
        CancellationToken cancellationToken)
    {
        var requestValidation = ValidateRequest(request);

        if (!requestValidation.IsSuccess)
            return requestValidation;

        if (currentUser.UserId is not long studentId)
            return WorkflowResult<SubmitAssignmentWorkResponse>.Forbidden("A trusted current student is required.");

        var target = await repository.FindAssignmentForSubmissionAsync(request.AssignmentId, studentId, cancellationToken);

        if (target is null)
            return WorkflowResult<SubmitAssignmentWorkResponse>.NotFound("Assignment was not found.");

        var courseId = target.Course.Id > 0 ? target.Course.Id : target.Assignment.ContextId;

        if (!await authorization.CanSubmitAssignmentAsync(courseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<SubmitAssignmentWorkResponse>.Forbidden("The current student cannot submit to this assignment.");

        var isNew = target.Submission is null;
        var submission = target.Submission ?? new Submission
        {
            AssignmentId = target.Assignment.Id > 0 ? target.Assignment.Id : request.AssignmentId,
            UserId = studentId,
            CourseId = courseId,
            Assignment = target.Assignment,
            Course = target.Course
        };

        if (submission.UserId != studentId)
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(["Submission student identity does not match the trusted current student."]);

        var result = SubmissionGradingService.Submit(
            submission,
            target.Assignment,
            new DomainActor(DomainCapability.Submit),
            timeProvider.GetUtcNow());

        if (!result.IsValid)
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(result.Errors);

        submission.Body = request.Body;
        submission.Url = request.Url;
        submission.SubmissionType = request.SubmissionType;

        if (isNew)
            await persistence.AddSubmissionAsync(submission, cancellationToken);

        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<SubmitAssignmentWorkResponse>.Success(
            new SubmitAssignmentWorkResponse(request.AssignmentId, studentId, submission.Attempt!.Value, submission.UpdatedAt!.Value));
    }

    private static WorkflowResult<SubmitAssignmentWorkResponse> ValidateRequest(SubmitAssignmentWorkRequest request)
    {
        if (request.AssignmentId <= 0)
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(["Assignment id is required."]);

        if (string.IsNullOrWhiteSpace(request.Body) &&
            string.IsNullOrWhiteSpace(request.Url) &&
            string.IsNullOrWhiteSpace(request.SubmissionType))
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(["Submission body, URL, or submission type is required."]);

        return WorkflowResult<SubmitAssignmentWorkResponse>.Success(null!);
    }
}
