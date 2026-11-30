/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Accounts;
using Domain.Enrollments;
using Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;

namespace Infrastructure.Security;

public sealed class LmsResourceAuthorization(LmsDbContext dbContext, ITrustedCurrentUser currentUser) : IResourceAuthorization
{
    public Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken) =>
        HasCourseAccountRoleAsync(courseId, RoleBaseType.AccountAdmin, cancellationToken);

    public Task<bool> CanCompleteCourseAsync(long courseId, CancellationToken cancellationToken) =>
        HasCourseAccountRoleAsync(courseId, RoleBaseType.AccountAdmin, cancellationToken);

    public Task<bool> CanReopenCourseAsync(long courseId, CancellationToken cancellationToken) =>
        HasCourseAccountRoleAsync(courseId, RoleBaseType.AccountAdmin, cancellationToken);

    public Task<bool> CanDeleteCourseAsync(long courseId, CancellationToken cancellationToken) =>
        HasCourseAccountRoleAsync(courseId, RoleBaseType.AccountAdmin, cancellationToken);

    public Task<bool> CanPublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) =>
        HasCourseRoleForAssignmentAsync(courseId, assignmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanUnpublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) =>
        HasCourseRoleForAssignmentAsync(courseId, assignmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanDeleteAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) =>
        HasCourseRoleForAssignmentAsync(courseId, assignmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public async Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var enrollmentBelongsToCourse = await dbContext.Set<Enrollment>()
            .AnyAsync(enrollment => enrollment.Id == enrollmentId && enrollment.CourseId == courseId, cancellationToken);

        return enrollmentBelongsToCourse && await HasCourseRoleAsync(courseId, userId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);
    }

    public Task<bool> CanCompleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) =>
        HasEnrollmentRoleAsync(courseId, enrollmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanRejectEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) =>
        HasEnrollmentRoleAsync(courseId, enrollmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanDeleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) =>
        HasEnrollmentRoleAsync(courseId, enrollmentId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanPublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) =>
        HasCourseRoleForModuleAsync(courseId, moduleId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanUnpublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) =>
        HasCourseRoleForModuleAsync(courseId, moduleId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanEvaluateModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) =>
        HasCourseRoleForModuleAsync(courseId, moduleId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment, RoleBaseType.StudentEnrollment);

    public Task<bool> CanSubmitAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) =>
        HasActiveCourseEnrollmentAsync(courseId, assignmentId, cancellationToken);

    public Task<bool> CanGradeSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken) =>
        HasCourseRoleForSubmissionAsync(courseId, assignmentId, submissionId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment, RoleBaseType.TaEnrollment);

    public Task<bool> CanPostGradeAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken) =>
        HasCourseRoleForSubmissionAsync(courseId, assignmentId, submissionId, cancellationToken, RoleBaseType.AccountAdmin, RoleBaseType.TeacherEnrollment);

    public Task<bool> CanViewPublishedGradeAsync(long courseId, long assignmentId, CancellationToken cancellationToken) =>
        HasActiveCourseEnrollmentAsync(courseId, assignmentId, cancellationToken);

    private async Task<bool> HasActiveCourseEnrollmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId)
            return false;

        return await dbContext.Assignments
            .Where(assignment => assignment.Id == assignmentId && assignment.ContextId == courseId)
            .Join(dbContext.Set<Enrollment>(), assignment => assignment.ContextId, enrollment => enrollment.CourseId, (_, enrollment) => enrollment)
            .AnyAsync(enrollment => enrollment.UserId == userId && enrollment.WorkflowState == EnrollmentWorkflowState.Active, cancellationToken);
    }

    private async Task<bool> HasCourseAccountRoleAsync(long courseId, RoleBaseType role, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var accountIds = await dbContext.Courses
            .Where(course => course.Id == courseId)
            .Select(course => new { course.AccountId, course.RootAccountId })
            .SingleOrDefaultAsync(cancellationToken);

        return accountIds is not null && await dbContext.AccountUsers
            .AnyAsync(accountUser => accountUser.UserId == userId && accountUser.WorkflowState == AccountUserState.Active &&
                (accountUser.AccountId == accountIds.AccountId || accountUser.AccountId == accountIds.RootAccountId) &&
                accountUser.Role.BaseRoleType == role && accountUser.Role.WorkflowState == RoleState.Active, cancellationToken);
    }

    private async Task<bool> HasCourseRoleAsync(long courseId, long userId, CancellationToken cancellationToken, params RoleBaseType[] roles) =>
        await dbContext.Enrollments
            .Where(enrollment => enrollment.CourseId == courseId && enrollment.UserId == userId && enrollment.WorkflowState == EnrollmentWorkflowState.Active)
            .AnyAsync(enrollment => roles.Contains(enrollment.Role.BaseRoleType), cancellationToken) ||
        await HasCourseAccountRoleAsync(courseId, RoleBaseType.AccountAdmin, cancellationToken);

    private async Task<bool> HasCourseRoleForSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken, params RoleBaseType[] roles)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var resourceMatches = await dbContext.Submissions
            .AnyAsync(submission => submission.Id == submissionId && submission.AssignmentId == assignmentId && submission.CourseId == courseId, cancellationToken);

        return resourceMatches && await HasCourseRoleAsync(courseId, userId, cancellationToken, roles);
    }

    private async Task<bool> HasCourseRoleForAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken, params RoleBaseType[] roles)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var resourceMatches = await dbContext.Assignments
            .AnyAsync(assignment => assignment.Id == assignmentId && assignment.ContextId == courseId, cancellationToken);

        return resourceMatches && await HasCourseRoleAsync(courseId, userId, cancellationToken, roles);
    }

    private async Task<bool> HasEnrollmentRoleAsync(long courseId, long enrollmentId, CancellationToken cancellationToken, params RoleBaseType[] roles)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var resourceMatches = await dbContext.Enrollments
            .AnyAsync(enrollment => enrollment.Id == enrollmentId && enrollment.CourseId == courseId, cancellationToken);

        return resourceMatches && await HasCourseRoleAsync(courseId, userId, cancellationToken, roles);
    }

    private async Task<bool> HasCourseRoleForModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken, params RoleBaseType[] roles)
    {
        if (currentUser.UserId is not long userId)
            return false;

        var resourceMatches = await dbContext.ContextModules
            .AnyAsync(module => module.Id == moduleId && module.ContextId == courseId && module.ContextType == "Course", cancellationToken);

        return resourceMatches && await HasCourseRoleAsync(courseId, userId, cancellationToken, roles);
    }
}
