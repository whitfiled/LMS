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
using Domain.Assignments;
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

        if (!requestValidation.IsValid)
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(requestValidation.Errors);

        if (currentUser.UserId is not long studentId)
            return WorkflowResult<SubmitAssignmentWorkResponse>.Forbidden("A trusted current student is required.");

        var target = await repository.FindAssignmentForSubmissionAsync(request.AssignmentId, studentId, cancellationToken);

        if (target is null)
            return WorkflowResult<SubmitAssignmentWorkResponse>.NotFound("Assignment was not found.");

        var courseId = target.Course.Id > 0 ? target.Course.Id : target.Assignment.ContextId;

        if (!await authorization.CanSubmitAssignmentAsync(courseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<SubmitAssignmentWorkResponse>.Forbidden("The current student cannot submit to this assignment.");

        var payloadValidation = ValidatePayload(target.Assignment, request);

        if (payloadValidation.Count > 0)
            return WorkflowResult<SubmitAssignmentWorkResponse>.DomainRejected(payloadValidation);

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

    private static RequestValidationResult ValidateRequest(SubmitAssignmentWorkRequest request)
    {
        var identifierValidation = WorkflowRequestValidator.PositiveIdentifier(request.AssignmentId, "Assignment");

        if (!identifierValidation.IsValid)
            return identifierValidation;

        if (string.IsNullOrWhiteSpace(request.SubmissionType))
            return RequestValidationResult.Invalid("Submission type is required.");

        return RequestValidationResult.Valid;
    }

    private static IReadOnlyList<string> ValidatePayload(
        AbstractAssignment assignment,
        SubmitAssignmentWorkRequest request)
    {
        var errors = new List<string>();
        var selectedType = request.SubmissionType!.Trim();
        var allowedTypes = assignment.SubmissionTypes
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (!allowedTypes.Contains(selectedType, StringComparer.OrdinalIgnoreCase))
            errors.Add("The selected submission type is not permitted for this assignment.");

        switch (selectedType.ToLowerInvariant())
        {
            case "online_text_entry":
                if (string.IsNullOrWhiteSpace(request.Body))
                    errors.Add("Online text submissions require a body.");
                if (!string.IsNullOrWhiteSpace(request.Url))
                    errors.Add("Online text submissions cannot include a URL.");
                break;

            case "online_url":
                if (string.IsNullOrWhiteSpace(request.Url))
                    errors.Add("Online URL submissions require a URL.");
                if (!string.IsNullOrWhiteSpace(request.Body))
                    errors.Add("Online URL submissions cannot include a body.");
                break;

            case "on_paper":
            case "offline":
            case "missing":
                break;

            default:
                errors.Add("The selected submission type is not supported by this workflow.");
                break;
        }

        return errors;
    }
}
