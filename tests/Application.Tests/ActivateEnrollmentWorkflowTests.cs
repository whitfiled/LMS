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
using Domain.Enrollments;
using Xunit;

namespace Application.Tests;

public sealed class ActivateEnrollmentWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Activates_enrollment_saves_once_and_uses_supplied_clock()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(EnrollmentWorkflowState.Active, enrollment.WorkflowState);
        Assert.Equal(Now, enrollment.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
        Assert.Equal(9, authorization.ActivatedCourseId);
        Assert.Equal(17, authorization.ActivatedEnrollmentId);
    }

    [Fact]
    public async Task Returns_not_found_without_authorizing_or_saving()
    {
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization();
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(null), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.NotFound, result.FailureKind);
        Assert.Equal(0, persistence.SaveCount);
        Assert.Null(authorization.ActivatedEnrollmentId);
    }

    [Fact]
    public async Task Denied_activation_targets_the_enrollment_course_and_does_not_mutate()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        var before = (enrollment.WorkflowState, enrollment.UpdatedAt);
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization { AllowActivation = false };
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (enrollment.WorkflowState, enrollment.UpdatedAt));
        Assert.Equal(9, authorization.ActivatedCourseId);
        Assert.Equal(17, authorization.ActivatedEnrollmentId);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Missing_related_enrollment_resource_is_rejected_without_saving()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        enrollment.CourseSection = null!;
        var persistence = new TestPersistence();
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(EnrollmentWorkflowState.Invited, enrollment.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Invalid_role_rejection_preserves_enrollment_and_does_not_save()
    {
        var enrollment = WorkflowFixtures.Enrollment();
        enrollment.Role = new Domain.Roles.Role { BaseRoleType = Domain.Roles.RoleBaseType.TeacherEnrollment };
        var persistence = new TestPersistence();
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(enrollment), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(EnrollmentWorkflowState.Invited, enrollment.WorkflowState);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Propagates_cancellation_from_enrollment_repository()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var workflow = new ActivateEnrollmentWorkflow(new TestEnrollmentRepository(WorkflowFixtures.Enrollment()), new TestPersistence(), new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => workflow.ExecuteAsync(new ActivateEnrollmentRequest(17), cancellation.Token));
    }
}
