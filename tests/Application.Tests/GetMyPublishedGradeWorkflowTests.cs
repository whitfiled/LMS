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

using Application.Workflows;
using Contracts.Workflows;
using Domain.Grading;
using Domain.Validation;
using Xunit;

namespace Application.Tests;

public sealed class GetMyPublishedGradeWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Returns_only_the_trusted_students_published_grade_without_saving()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment, 7);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", "feedback", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(submission, new DomainActor(DomainCapability.PostGrades), Now).IsValid);
        var repository = new TestSubmissionRepository
        {
            GradeViewTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission),
            StudentSubmission = submission
        };
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = Create(repository, authorization);

        var result = await workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(8, result.Value!.Score);
        Assert.Equal("B", result.Value.Grade);
        Assert.Equal("feedback", result.Value.Feedback);
        Assert.True(result.Value.IsPublished);
        Assert.Equal(7, repository.RequestedStudentId);
        Assert.Equal(9, authorization.ViewedCourseId);
        Assert.Equal(42, authorization.ViewedAssignmentId);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Unpublished_values_are_not_returned()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment, 7);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", "private", Now).IsValid);
        var repository = new TestSubmissionRepository
        {
            GradeViewTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission),
            StudentSubmission = submission
        };
        var workflow = Create(repository, new TestAuthorization());

        var result = await workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value!.Score);
        Assert.Null(result.Value.Grade);
        Assert.Null(result.Value.Feedback);
        Assert.False(result.Value.IsPublished);
    }

    [Fact]
    public async Task Student_isolation_and_deleted_visibility_are_preserved()
    {
        var assignment = WorkflowFixtures.Assignment();
        var otherStudentsSubmission = WorkflowFixtures.Submission(assignment, 8);
        WorkflowFixtures.AcceptSubmission(otherStudentsSubmission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(otherStudentsSubmission, assignment, new DomainActor(DomainCapability.Grade), 9, "A", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(otherStudentsSubmission, new DomainActor(DomainCapability.PostGrades), Now).IsValid);
        var repository = new TestSubmissionRepository
        {
            GradeViewTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), otherStudentsSubmission),
            StudentSubmission = otherStudentsSubmission
        };
        var workflow = Create(repository, new TestAuthorization());

        var otherStudentResult = await workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, otherStudentResult.FailureKind);

        var deletedOwnSubmission = WorkflowFixtures.Submission(assignment, 7);
        WorkflowFixtures.AcceptSubmission(deletedOwnSubmission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(deletedOwnSubmission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(deletedOwnSubmission, new DomainActor(DomainCapability.PostGrades), Now).IsValid);
        deletedOwnSubmission.TryDelete(Now, out _);
        repository.StudentSubmission = deletedOwnSubmission;
        var deletedResult = await workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), CancellationToken.None);
        Assert.True(deletedResult.IsSuccess);
        Assert.False(deletedResult.Value!.IsPublished);
        Assert.Null(deletedResult.Value.Score);
    }

    [Fact]
    public async Task Denied_read_does_not_load_or_save_a_submission()
    {
        var assignment = WorkflowFixtures.Assignment();
        var repository = new TestSubmissionRepository
        {
            GradeViewTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), null)
        };
        var authorization = new TestAuthorization { AllowView = false };
        var workflow = Create(repository, authorization);

        var result = await workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Null(repository.RequestedStudentId);
    }

    [Fact]
    public async Task Read_cancellation_is_propagated()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var workflow = Create(new TestSubmissionRepository(), new TestAuthorization());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            workflow.ExecuteAsync(new GetMyPublishedGradeRequest(42), cancellation.Token));
    }

    private static GetMyPublishedGradeWorkflow Create(
        TestSubmissionRepository repository,
        TestAuthorization authorization) =>
        new(repository, new TestCurrentUser(7), authorization);
}
