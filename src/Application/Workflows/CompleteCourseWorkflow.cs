/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class CompleteCourseWorkflow(
    ICourseWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<CompleteCourseResponse>> ExecuteAsync(CompleteCourseRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.CourseId, "Course");

        if (!validation.IsValid)
            return WorkflowResult<CompleteCourseResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<CompleteCourseResponse>.Forbidden("A trusted current user is required.");

        var course = await repository.FindForPublishingAsync(request.CourseId, cancellationToken);

        if (course is null)
            return WorkflowResult<CompleteCourseResponse>.NotFound("Course was not found.");

        if (!await authorization.CanCompleteCourseAsync(request.CourseId, cancellationToken))
            return WorkflowResult<CompleteCourseResponse>.Forbidden("The current user cannot complete this course.");

        if (!course.TryComplete(out var error))
            return WorkflowResult<CompleteCourseResponse>.DomainRejected([error]);

        course.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<CompleteCourseResponse>.Success(new(request.CourseId, course.WorkflowState.ToString(), course.UpdatedAt));
    }
}
