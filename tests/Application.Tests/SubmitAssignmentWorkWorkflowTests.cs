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
using Domain.Assignments;
using Domain.Submissions;
using Xunit;

namespace Application.Tests;

public sealed class SubmitAssignmentWorkWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Creates_and_accepts_first_submission_for_the_trusted_student()
    {
        var assignment = WorkflowFixtures.Assignment();
        var repository = new TestSubmissionRepository
        {
            AssignmentTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), null)
        };
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = Create(repository, persistence, authorization);

        var result = await workflow.ExecuteAsync(
            new SubmitAssignmentWorkRequest(42, "answer", SubmissionType: "online_text_entry"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value!.Attempt);
        Assert.Equal(7, result.Value.StudentId);
        Assert.Equal("answer", persistence.AddedSubmission!.Body);
        Assert.Equal("online_text_entry", persistence.AddedSubmission.SubmissionType);
        Assert.Equal(1, persistence.AddSubmissionCount);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(7, repository.RequestedStudentId);
        Assert.Equal(9, authorization.SubmittedCourseId);
        Assert.Equal(42, authorization.SubmittedAssignmentId);
        Assert.Equal(Now, persistence.AddedSubmission.UpdatedAt);
    }

    [Fact]
    public async Task Resubmission_reuses_existing_work_and_saves_once()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        var repository = new TestSubmissionRepository
        {
            AssignmentTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission)
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization());

        var result = await workflow.ExecuteAsync(
            new SubmitAssignmentWorkRequest(42, "second answer", SubmissionType: "online_text_entry"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, submission.Attempt);
        Assert.Equal("second answer", submission.Body);
        Assert.Equal(0, persistence.AddSubmissionCount);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(Now, submission.UpdatedAt);
    }

    [Fact]
    public async Task Authorization_denial_leaves_existing_submission_unchanged()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        submission.Body = "original";
        var before = (submission.Attempt, submission.WorkflowState, submission.Body, submission.UpdatedAt);
        var repository = new TestSubmissionRepository
        {
            AssignmentTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission)
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization { AllowSubmit = false });

        var result = await workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42, "changed", SubmissionType: "online_text_entry"), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (submission.Attempt, submission.WorkflowState, submission.Body, submission.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Locked_assignment_rejection_does_not_mutate_or_save()
    {
        var assignment = WorkflowFixtures.Assignment();
        assignment.UnlockAt = Now.AddMinutes(1);
        var submission = WorkflowFixtures.Submission(assignment);
        var before = (submission.Attempt, submission.WorkflowState, submission.Body, submission.UpdatedAt);
        var persistence = new TestPersistence();
        var repository = new TestSubmissionRepository
        {
            AssignmentTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission)
        };
        var workflow = Create(repository, persistence, new TestAuthorization());

        var result = await workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42, "too early", SubmissionType: "online_text_entry"), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(before, (submission.Attempt, submission.WorkflowState, submission.Body, submission.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Exhausted_attempts_and_deleted_submissions_are_rejected()
    {
        var assignment = WorkflowFixtures.Assignment();
        assignment.AllowedAttempts = 1;
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        var repository = new TestSubmissionRepository
        {
            AssignmentTarget = new AssignmentSubmissionTarget(assignment, WorkflowFixtures.Course(), submission)
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization());

        var exhausted = await workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42, "again", SubmissionType: "online_text_entry"), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, exhausted.FailureKind);
        Assert.Equal(1, submission.Attempt);
        Assert.Equal(0, persistence.SaveCount);

        Assert.True(submission.TryDelete(Now, out _));
        var deleted = await workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42, "restore", SubmissionType: "online_text_entry"), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, deleted.FailureKind);
        Assert.Equal(SubmissionWorkflowState.Deleted, submission.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Invalid_payload_and_cancellation_are_handled_without_saving()
    {
        var persistence = new TestPersistence();
        var repository = new TestSubmissionRepository();
        var workflow = Create(repository, persistence, new TestAuthorization());

        var invalid = await workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, invalid.FailureKind);
        Assert.Equal(0, persistence.SaveCount);

        repository.AssignmentTarget = new AssignmentSubmissionTarget(
            WorkflowFixtures.Assignment(),
            WorkflowFixtures.Course(),
            null);

        var missingBody = await workflow.ExecuteAsync(
            new SubmitAssignmentWorkRequest(42, SubmissionType: "online_text_entry"),
            CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, missingBody.FailureKind);
        Assert.Equal(0, persistence.SaveCount);

        var wrongTypeAssignment = WorkflowFixtures.Assignment();
        wrongTypeAssignment.SubmissionTypes = "online_url";
        repository.AssignmentTarget = new AssignmentSubmissionTarget(
            wrongTypeAssignment,
            WorkflowFixtures.Course(),
            null);

        var wrongType = await workflow.ExecuteAsync(
            new SubmitAssignmentWorkRequest(42, "answer", SubmissionType: "online_text_entry"),
            CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, wrongType.FailureKind);
        Assert.Equal(0, persistence.SaveCount);

        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            workflow.ExecuteAsync(new SubmitAssignmentWorkRequest(42, "answer", SubmissionType: "online_text_entry"), cancellation.Token));
    }

    private static SubmitAssignmentWorkWorkflow Create(
        TestSubmissionRepository repository,
        TestPersistence persistence,
        TestAuthorization authorization) =>
        new(repository, persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));
}
