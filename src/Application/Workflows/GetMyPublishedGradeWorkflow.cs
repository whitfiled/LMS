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

public sealed class GetMyPublishedGradeWorkflow(
    ISubmissionWorkflowRepository repository,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization)
{
    public async Task<WorkflowResult<MyPublishedGradeResponse>> ExecuteAsync(
        GetMyPublishedGradeRequest request,
        CancellationToken cancellationToken)
    {
        var requestValidation = WorkflowRequestValidator.PositiveIdentifier(request.AssignmentId, "Assignment");

        if (!requestValidation.IsValid)
            return WorkflowResult<MyPublishedGradeResponse>.DomainRejected(requestValidation.Errors);

        if (currentUser.UserId is not long studentId)
            return WorkflowResult<MyPublishedGradeResponse>.Forbidden("A trusted current student is required.");

        var assignmentTarget = await repository.FindAssignmentForGradeViewAsync(request.AssignmentId, cancellationToken);

        if (assignmentTarget is null)
            return WorkflowResult<MyPublishedGradeResponse>.NotFound("Assignment was not found.");

        var courseId = assignmentTarget.Course.Id > 0 ? assignmentTarget.Course.Id : assignmentTarget.Assignment.ContextId;

        if (!await authorization.CanViewPublishedGradeAsync(courseId, request.AssignmentId, cancellationToken))
            return WorkflowResult<MyPublishedGradeResponse>.Forbidden("The current student cannot view this assignment grade.");

        var submission = await repository.FindStudentSubmissionAsync(request.AssignmentId, studentId, cancellationToken);

        if (submission is null)
            return WorkflowResult<MyPublishedGradeResponse>.NotFound("Student submission was not found.");

        if (submission.UserId != studentId)
            return WorkflowResult<MyPublishedGradeResponse>.DomainRejected(["Submission student identity does not match the trusted current student."]);

        var view = GradeVisibility.GetStudentView(submission, new DomainActor(DomainCapability.ViewPublishedGrades));

        return WorkflowResult<MyPublishedGradeResponse>.Success(
            new MyPublishedGradeResponse(view.Grade, view.Score, view.Feedback, view.IsPublished));
    }
}
