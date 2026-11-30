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

namespace Application.Workflows;

public sealed class PublishCourseWorkflow(
    ICourseWorkflowRepository repository,
    IWorkflowPersistence persistence,
    ITrustedCurrentUser currentUser,
    IResourceAuthorization authorization,
    TimeProvider timeProvider)
{
    public async Task<WorkflowResult<PublishCourseResponse>> ExecuteAsync(PublishCourseRequest request, CancellationToken cancellationToken)
    {
        var requestValidation = WorkflowRequestValidator.PositiveIdentifier(request.CourseId, "Course");

        if (!requestValidation.IsValid)
            return WorkflowResult<PublishCourseResponse>.DomainRejected(requestValidation.Errors);

        var course = await repository.FindForPublishingAsync(request.CourseId, cancellationToken);

        if (course is null)
            return WorkflowResult<PublishCourseResponse>.NotFound("Course was not found.");

        if (currentUser.UserId is null || !await authorization.CanPublishCourseAsync(request.CourseId, cancellationToken))
            return WorkflowResult<PublishCourseResponse>.Forbidden("The current user cannot publish this course.");

        if (course.Account is null || course.RootAccount is null || course.EnrollmentTerm is null)
            return WorkflowResult<PublishCourseResponse>.DomainRejected(["Course account, root account, and enrollment term are required."]);

        if (!course.TryPublish(out var error))
            return WorkflowResult<PublishCourseResponse>.DomainRejected([error]);

        course.UpdatedAt = timeProvider.GetUtcNow();

        await persistence.SaveChangesAsync(cancellationToken);

        return WorkflowResult<PublishCourseResponse>.Success(new PublishCourseResponse(request.CourseId, course.WorkflowState.ToString(), course.UpdatedAt));
    }
}
