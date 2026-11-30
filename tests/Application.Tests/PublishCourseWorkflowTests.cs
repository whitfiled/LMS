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
using Domain.Courses;
using Xunit;

namespace Application.Tests;

public sealed class PublishCourseWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Publishes_course_saves_once_and_uses_supplied_clock()
    {
        var course = WorkflowFixtures.Course();
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishCourseRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(CourseState.Available, course.WorkflowState);
        Assert.Equal(Now, course.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(42, authorization.PublishedCourseId);
        Assert.Equal(42, result.Value!.CourseId);
    }

    [Fact]
    public async Task Returns_not_found_without_authorizing_or_saving()
    {
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(null), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishCourseRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.NotFound, result.FailureKind);
        Assert.Equal(0, persistence.SaveCount);
        Assert.Null(authorization.PublishedCourseId);
    }

    [Fact]
    public async Task Denied_course_publication_does_not_mutate_or_save()
    {
        var course = WorkflowFixtures.Course();
        var before = (course.WorkflowState, course.UpdatedAt);
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization { AllowPublish = false };
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishCourseRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (course.WorkflowState, course.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
        Assert.Equal(42, authorization.PublishedCourseId);
    }

    [Fact]
    public async Task Missing_related_course_resource_is_rejected_without_saving()
    {
        var course = WorkflowFixtures.Course();
        course.RootAccount = null!;
        var persistence = new TestPersistence();
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishCourseRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(CourseState.Created, course.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Invalid_course_transition_preserves_state_and_does_not_save()
    {
        var course = WorkflowFixtures.Course();
        Assert.True(course.TryPublish(out _));
        course.UpdatedAt = Now.AddMinutes(-1);
        var persistence = new TestPersistence();
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishCourseRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(CourseState.Available, course.WorkflowState);
        Assert.Equal(Now.AddMinutes(-1), course.UpdatedAt);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Propagates_cancellation_from_course_repository()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var workflow = new PublishCourseWorkflow(new TestCourseRepository(WorkflowFixtures.Course()), new TestPersistence(), new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => workflow.ExecuteAsync(new PublishCourseRequest(42), cancellation.Token));
    }
}
