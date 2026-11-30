/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class ReopenCourseWorkflow(
    ICourseWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<ReopenCourseResponse>> ExecuteAsync(ReopenCourseRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.CourseId, "Course");

        if (!validation.IsValid)
            return WorkflowResult<ReopenCourseResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<ReopenCourseResponse>.Forbidden("A trusted current user is required.");

        var course = await repository.FindForPublishingAsync(request.CourseId, cancellationToken);

        if (course is null)
            return WorkflowResult<ReopenCourseResponse>.NotFound("Course was not found.");

        if (!await authorization.CanReopenCourseAsync(request.CourseId, cancellationToken))
            return WorkflowResult<ReopenCourseResponse>.Forbidden("The current user cannot reopen this course.");

        if (!course.TryReopen(out var error))
            return WorkflowResult<ReopenCourseResponse>.DomainRejected([error]);

        course.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<ReopenCourseResponse>.Success(new(request.CourseId, course.WorkflowState.ToString(), course.UpdatedAt));
    }
}
