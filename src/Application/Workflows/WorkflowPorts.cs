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

using Domain.Courses;
using Domain.Enrollments;
using Domain.Assignments;
using Domain.Submissions;

namespace Application.Workflows;

public interface ICourseWorkflowRepository
{
    Task<Course?> FindForPublishingAsync(long courseId, CancellationToken cancellationToken);
}

public interface IEnrollmentWorkflowRepository
{
    Task<Enrollment?> FindForActivationAsync(long enrollmentId, CancellationToken cancellationToken);
}

public interface IWorkflowPersistence
{
    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task AddSubmissionAsync(Submission submission, CancellationToken cancellationToken);
}

public interface ITrustedCurrentUser
{
    long? UserId { get; }
}

public interface IResourceAuthorization
{
    Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken);

    Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);

    Task<bool> CanSubmitAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken);

    Task<bool> CanGradeSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken);

    Task<bool> CanPostGradeAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken);

    Task<bool> CanViewPublishedGradeAsync(long courseId, long assignmentId, CancellationToken cancellationToken);
}

public sealed record AssignmentSubmissionTarget(AbstractAssignment Assignment, Course Course, Submission? Submission);

public sealed record SubmissionWorkflowTarget(Submission Submission, AbstractAssignment Assignment, Course Course);

public interface ISubmissionWorkflowRepository
{
    Task<AssignmentSubmissionTarget?> FindAssignmentForSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken);

    Task<SubmissionWorkflowTarget?> FindSubmissionForGradingAsync(long submissionId, CancellationToken cancellationToken);

    Task<SubmissionWorkflowTarget?> FindSubmissionForPostingAsync(long submissionId, CancellationToken cancellationToken);

    Task<AssignmentSubmissionTarget?> FindAssignmentForGradeViewAsync(long assignmentId, CancellationToken cancellationToken);

    Task<Submission?> FindStudentSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken);
}
