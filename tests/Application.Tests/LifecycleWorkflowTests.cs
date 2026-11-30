/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Contracts.Workflows;
using Domain.Assignments;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Roles;
using Xunit;

namespace Application.Tests;

public sealed class LifecycleWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Unpublishes_assignment_and_saves_once()
    {
        var assignment = WorkflowFixtures.Assignment();
        var persistence = new TestPersistence();
        var workflow = new UnpublishAssignmentWorkflow(new TestAssignmentWorkflowRepository(new(assignment, 9)), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new UnpublishAssignmentRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(AssignmentWorkflowState.Unpublished, assignment.WorkflowState);
        Assert.Equal(Now, assignment.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Denied_assignment_deletion_preserves_state_and_does_not_save()
    {
        var assignment = WorkflowFixtures.Assignment();
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization { AllowDeleteAssignment = false };
        var workflow = new DeleteAssignmentWorkflow(new TestAssignmentWorkflowRepository(new(assignment, 9)), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new DeleteAssignmentRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(AssignmentWorkflowState.Published, assignment.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Completes_published_course_and_uses_clock()
    {
        var course = WorkflowFixtures.Course();
        Assert.True(course.TryPublish(out _));
        var persistence = new TestPersistence();
        var workflow = new CompleteCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new CompleteCourseRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(CourseState.Completed, course.WorkflowState);
        Assert.Equal(Now, course.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Invalid_course_transition_preserves_state_and_does_not_save()
    {
        var course = WorkflowFixtures.Course();
        var persistence = new TestPersistence();
        var workflow = new CompleteCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new CompleteCourseRequest(42), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(CourseState.Created, course.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Reopens_completed_course_and_saves_once()
    {
        var course = WorkflowFixtures.Course();
        Assert.True(course.TryPublish(out _));
        Assert.True(course.TryComplete(out _));
        var persistence = new TestPersistence();
        var workflow = new ReopenCourseWorkflow(new TestCourseRepository(course), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ReopenCourseRequest(42), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(CourseState.Available, course.WorkflowState);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Completes_active_enrollment_and_sets_completion_time()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        Assert.True(enrollment.TryActivate(out _));
        var persistence = new TestPersistence();
        var workflow = new CompleteEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new CompleteEnrollmentRequest(11), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(Domain.Enrollments.EnrollmentWorkflowState.Completed, enrollment.WorkflowState);
        Assert.Equal(Now, enrollment.CompletedAt);
        Assert.Equal(Now, enrollment.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Denied_enrollment_rejection_preserves_state_and_does_not_save()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization { AllowRejectEnrollment = false };
        var workflow = new RejectEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new RejectEnrollmentRequest(11), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(Domain.Enrollments.EnrollmentWorkflowState.Invited, enrollment.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }
}
