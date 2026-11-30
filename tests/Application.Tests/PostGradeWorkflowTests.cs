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

public sealed class PostGradeWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Posts_existing_grade_and_saves_once()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", "feedback", Now).IsValid);
        var repository = new TestSubmissionRepository
        {
            PostingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = Create(repository, persistence, authorization);

        var result = await workflow.ExecuteAsync(new PostGradeRequest(55), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(Now, submission.PostedAt);
        Assert.Equal(8, submission.PublishedScore);
        Assert.Equal("B", submission.PublishedGrade);
        Assert.Equal("feedback", submission.PublishedFeedback);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(9, authorization.PostedCourseId);
        Assert.Equal(42, authorization.PostedAssignmentId);
        Assert.Equal(55, authorization.PostedSubmissionId);
    }

    [Fact]
    public async Task Unauthorized_posting_does_not_mutate_or_save()
    {
        var assignment = WorkflowFixtures.Assignment();
        var submission = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(submission, assignment, Now);
        Assert.True(SubmissionGradingService.Grade(submission, assignment, new DomainActor(DomainCapability.Grade), 8, "B", Now).IsValid);
        var before = (submission.PostedAt, submission.PublishedScore, submission.PublishedGrade, submission.WorkflowState);
        var persistence = new TestPersistence();
        var repository = new TestSubmissionRepository
        {
            PostingTarget = new SubmissionWorkflowTarget(submission, assignment, WorkflowFixtures.Course())
        };
        var workflow = Create(repository, persistence, new TestAuthorization { AllowPost = false });

        var result = await workflow.ExecuteAsync(new PostGradeRequest(55), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (submission.PostedAt, submission.PublishedScore, submission.PublishedGrade, submission.WorkflowState));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Ungraded_and_deleted_submissions_are_not_posted()
    {
        var assignment = WorkflowFixtures.Assignment();
        var ungraded = WorkflowFixtures.Submission(assignment);
        WorkflowFixtures.AcceptSubmission(ungraded, assignment, Now);
        var persistence = new TestPersistence();
        var repository = new TestSubmissionRepository
        {
            PostingTarget = new SubmissionWorkflowTarget(ungraded, assignment, WorkflowFixtures.Course())
        };
        var workflow = Create(repository, persistence, new TestAuthorization());

        var ungradedResult = await workflow.ExecuteAsync(new PostGradeRequest(55), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, ungradedResult.FailureKind);

        Assert.True(ungraded.TryDelete(Now, out _));
        var deletedResult = await workflow.ExecuteAsync(new PostGradeRequest(55), CancellationToken.None);
        Assert.Equal(WorkflowFailureKind.DomainRejected, deletedResult.FailureKind);
        Assert.Equal(0, persistence.SaveCount);
    }

    private static PostGradeWorkflow Create(
        TestSubmissionRepository repository,
        TestPersistence persistence,
        TestAuthorization authorization) =>
        new(repository, persistence, new TestCurrentUser(99), authorization, new FixedTimeProvider(Now));
}
