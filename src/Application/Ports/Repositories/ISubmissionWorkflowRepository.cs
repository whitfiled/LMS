/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Submissions;

namespace Application.Workflows;

public interface ISubmissionWorkflowRepository
{
    Task<AssignmentSubmissionTarget?> FindAssignmentForSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken);

    Task<SubmissionWorkflowTarget?> FindSubmissionForGradingAsync(long submissionId, CancellationToken cancellationToken);

    Task<SubmissionWorkflowTarget?> FindSubmissionForPostingAsync(long submissionId, CancellationToken cancellationToken);

    Task<AssignmentSubmissionTarget?> FindAssignmentForGradeViewAsync(long assignmentId, CancellationToken cancellationToken);

    Task<Submission?> FindStudentSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken);
}
