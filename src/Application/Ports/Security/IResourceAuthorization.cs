/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Application.Workflows;

public interface IResourceAuthorization
{
    Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken);

    Task<bool> CanCompleteCourseAsync(long courseId, CancellationToken cancellationToken);

    Task<bool> CanReopenCourseAsync(long courseId, CancellationToken cancellationToken);

    Task<bool> CanDeleteCourseAsync(long courseId, CancellationToken cancellationToken);

    Task<bool> CanPublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken);

    Task<bool> CanUnpublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken);

    Task<bool> CanDeleteAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken);

    Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);

    Task<bool> CanCompleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);

    Task<bool> CanRejectEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);

    Task<bool> CanDeleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);

    Task<bool> CanPublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken);

    Task<bool> CanUnpublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken);

    Task<bool> CanEvaluateModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken);

    Task<bool> CanSubmitAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken);

    Task<bool> CanGradeSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken);

    Task<bool> CanPostGradeAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken);

    Task<bool> CanViewPublishedGradeAsync(long courseId, long assignmentId, CancellationToken cancellationToken);
}
