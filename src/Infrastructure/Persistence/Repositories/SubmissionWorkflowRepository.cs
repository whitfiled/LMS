/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Assignments;
using Domain.Courses;
using Domain.Submissions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class SubmissionWorkflowRepository(LmsDbContext dbContext) : ISubmissionWorkflowRepository
{
    public async Task<AssignmentSubmissionTarget?> FindAssignmentForSubmissionAsync(
        long assignmentId,
        long studentId,
        CancellationToken cancellationToken)
    {
        var assignment = await FindAssignmentAsync(assignmentId, cancellationToken);

        if (assignment is null)
            return null;

        var course = await FindCourseAsync(assignment.ContextId, cancellationToken);

        if (course is null)
            return null;

        var submission = await dbContext.Submissions
            .SingleOrDefaultAsync(item => item.AssignmentId == assignmentId && item.UserId == studentId, cancellationToken);

        return new AssignmentSubmissionTarget(assignment, course, submission);
    }

    public Task<SubmissionWorkflowTarget?> FindSubmissionForGradingAsync(long submissionId, CancellationToken cancellationToken) =>
        FindSubmissionTargetAsync(submissionId, cancellationToken);

    public Task<SubmissionWorkflowTarget?> FindSubmissionForPostingAsync(long submissionId, CancellationToken cancellationToken) =>
        FindSubmissionTargetAsync(submissionId, cancellationToken);

    public async Task<AssignmentSubmissionTarget?> FindAssignmentForGradeViewAsync(long assignmentId, CancellationToken cancellationToken)
    {
        var assignment = await FindAssignmentAsync(assignmentId, cancellationToken);

        if (assignment is null)
            return null;

        var course = await FindCourseAsync(assignment.ContextId, cancellationToken);

        return course is null ? null : new AssignmentSubmissionTarget(assignment, course, null);
    }

    public Task<Submission?> FindStudentSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken) =>
        dbContext.Submissions
            .SingleOrDefaultAsync(item => item.AssignmentId == assignmentId && item.UserId == studentId, cancellationToken);

    private async Task<SubmissionWorkflowTarget?> FindSubmissionTargetAsync(long submissionId, CancellationToken cancellationToken)
    {
        var submission = await dbContext.Submissions
            .SingleOrDefaultAsync(item => item.Id == submissionId, cancellationToken);

        if (submission is null)
            return null;

        var assignment = await FindAssignmentAsync(submission.AssignmentId, cancellationToken);
        var course = assignment is null ? null : await FindCourseAsync(assignment.ContextId, cancellationToken);

        return assignment is null || course is null ? null : new SubmissionWorkflowTarget(submission, assignment, course);
    }

    private Task<Assignment?> FindAssignmentAsync(long assignmentId, CancellationToken cancellationToken) =>
        dbContext.Assignments.SingleOrDefaultAsync(assignment => assignment.Id == assignmentId, cancellationToken);

    private Task<Course?> FindCourseAsync(long courseId, CancellationToken cancellationToken) =>
        dbContext.Courses.SingleOrDefaultAsync(course => course.Id == courseId, cancellationToken);
}
