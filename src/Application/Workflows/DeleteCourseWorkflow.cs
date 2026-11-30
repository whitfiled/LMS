/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Contracts.Validation;
using Contracts.Workflows;

namespace Application.Workflows;

public sealed class DeleteCourseWorkflow(
    ICourseWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<DeleteCourseResponse>> ExecuteAsync(DeleteCourseRequest request, CancellationToken cancellationToken)
    {
        var validation = WorkflowRequestValidator.PositiveIdentifier(request.CourseId, "Course");

        if (!validation.IsValid)
            return WorkflowResult<DeleteCourseResponse>.DomainRejected(validation.Errors);

        if (currentUser.UserId is null)
            return WorkflowResult<DeleteCourseResponse>.Forbidden("A trusted current user is required.");

        var course = await repository.FindForPublishingAsync(request.CourseId, cancellationToken);

        if (course is null)
            return WorkflowResult<DeleteCourseResponse>.NotFound("Course was not found.");

        if (!await authorization.CanDeleteCourseAsync(request.CourseId, cancellationToken))
            return WorkflowResult<DeleteCourseResponse>.Forbidden("The current user cannot delete this course.");

        if (!course.TryDelete(out var error))
            return WorkflowResult<DeleteCourseResponse>.DomainRejected([error]);

        course.UpdatedAt = timeProvider.GetUtcNow();
        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<DeleteCourseResponse>.Success(new(request.CourseId, course.WorkflowState.ToString(), course.UpdatedAt));
    }
}
