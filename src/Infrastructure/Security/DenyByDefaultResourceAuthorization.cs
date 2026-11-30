/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;

namespace Infrastructure.Security;

/// <summary>
/// Safe default until authenticated resource policies are configured.
/// Replace this adapter before protected workflows are exposed through the API.
/// </summary>
public sealed class DenyByDefaultResourceAuthorization : IResourceAuthorization
{
    public Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanCompleteCourseAsync(long courseId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanReopenCourseAsync(long courseId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanDeleteCourseAsync(long courseId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanPublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanUnpublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanDeleteAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanCompleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanRejectEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanDeleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanPublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanUnpublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanEvaluateModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanSubmitAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanGradeSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanPostGradeAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    public Task<bool> CanViewPublishedGradeAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => DenyAsync(cancellationToken);

    private static Task<bool> DenyAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(false);
    }
}
