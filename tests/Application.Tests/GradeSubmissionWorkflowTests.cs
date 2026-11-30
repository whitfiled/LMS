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
using Domain.Submissions;
using Domain.Validation;
using Xunit;

namespace Application.Tests;

public sealed class GradeSubmissionWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Grades_submission_without_posting_and_saves_once()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        var repository = new TestSubmissionRepository
        {
            GradingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = Create(repository, persistence, authorization);

        var result = await workflow.ExecuteAsync(
            new GradeSubmissionRequest(55, 8, "B", "reviewed"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(8, submission.Score);
        Assert.Equal("B", submission.Grade);
        Assert.Equal("reviewed", submission.Feedback);
        Assert.Null(submission.PostedAt);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(9, authorization.GradedCourseId);
        Assert.Equal(42, authorization.GradedAssignmentId);
        Assert.Equal(55, authorization.GradedSubmissionId);
        Assert.Equal(Now, submission.GradedAt);
    }

    [Fact]
    public async Task Unauthorized_grading_leaves_submission_unchanged()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        var before = (submission.Score, submission.Grade, submission.Feedback, submission.WorkflowState, submission.UpdatedAt);
        var repository = new TestSubmissionRepository
        {
            GradingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization { AllowGrade = false });

        var result = await workflow.ExecuteAsync(new GradeSubmissionRequest(55, 8, "B"), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (submission.Score, submission.Grade, submission.Feedback, submission.WorkflowState, submission.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Offline_work_is_supported_and_nonfinite_scores_are_rejected()
    {
        var assignment = WorkflowFixtures.Assignment();
        assignment.SubmissionTypes = "on_paper";
        var submission = WorkflowFixtures.Submission(assignment);
        var repository = new TestSubmissionRepository
        {
            GradingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization());

        var offline = await workflow.ExecuteAsync(new GradeSubmissionRequest(55, -1, "F"), CancellationToken.None);
        Assert.True(offline.IsSuccess);
        Assert.Null(submission.Attempt);
        Assert.Equal(1, persistence.SaveCount);

        var before = (submission.Score, submission.Grade, submission.UpdatedAt);
        var nonfinite = await workflow.ExecuteAsync(new GradeSubmissionRequest(55, double.NaN, "A"), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, nonfinite.FailureKind);
        Assert.Equal(before, (submission.Score, submission.Grade, submission.UpdatedAt));
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Deleted_submission_is_not_graded()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(submission.TryDelete(Now, out _));
        var before = (submission.WorkflowState, submission.UpdatedAt, submission.Score);
        var persistence = new TestPersistence();
        var repository = new TestSubmissionRepository
        {
            GradingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var workflow = Create(repository, persistence, new TestAuthorization());

        var result = await workflow.ExecuteAsync(new GradeSubmissionRequest(55, 8, "B"), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(before, (submission.WorkflowState, submission.UpdatedAt, submission.Score));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Regrading_hides_replacement_values_until_posted_again()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 7, "C", "old", Now).IsValid);
        Assert.True(SubmissionGradingService.PostGrade(submission, new DomainActor(DomainCapability.PostGrades), Now).IsValid);
        var repository = new TestSubmissionRepository
        {
            GradingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var persistence = new TestPersistence();
        var workflow = Create(repository, persistence, new TestAuthorization());

        var result = await workflow.ExecuteAsync(new GradeSubmissionRequest(55, 9, "A", "new"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(submission.PostedAt);
        Assert.False(GradeVisibility.GetStudentView(submission, new DomainActor(DomainCapability.ViewPublishedGrades)).IsPublished);
    }

    private static GradeSubmissionWorkflow Create(
        TestSubmissionRepository repository,
        TestPersistence persistence,
        TestAuthorization authorization) =>
        new(repository, persistence, new TestCurrentUser(99), authorization, new FixedTimeProvider(Now));
}
