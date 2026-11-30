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
using Domain.Accounts;
using Domain.Assignments;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Grading;
using Domain.Modules;
using Domain.Roles;
using Domain.Submissions;
using Domain.Terms;
using Domain.Validation;

namespace Application.Tests;

internal sealed class FixedTimeProvider(DateTimeOffset timestamp) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => timestamp;
}

internal sealed class TestCurrentUser(long? userId) : ITrustedCurrentUser
{
    public long? UserId { get; } = userId;
}

internal sealed class TestPersistence : IWorkflowPersistence
{
    public int SaveCount { get; private set; }
    public int AddSubmissionCount { get; private set; }
    public CancellationToken LastToken { get; private set; }

    public Submission? AddedSubmission { get; private set; }

    public Task AddSubmissionAsync(Submission submission, CancellationToken cancellationToken)
    {
        AddSubmissionCount++;
        AddedSubmission = submission;
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        LastToken = cancellationToken;
        return Task.CompletedTask;
    }
}

internal sealed class TestAuthorization : IResourceAuthorization
{
    public bool AllowPublish { get; set; } = true;
    public bool AllowActivation { get; set; } = true;
    public long? PublishedCourseId { get; private set; }
    public long? ActivatedCourseId { get; private set; }
    public long? ActivatedEnrollmentId { get; private set; }

    public Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PublishedCourseId = courseId;
        return Task.FromResult(AllowPublish);
    }

    public bool AllowCompleteCourse { get; set; } = true;
    public bool AllowReopenCourse { get; set; } = true;
    public bool AllowDeleteCourse { get; set; } = true;

    public Task<bool> CanCompleteCourseAsync(long courseId, CancellationToken cancellationToken) => Task.FromResult(AllowCompleteCourse);

    public Task<bool> CanReopenCourseAsync(long courseId, CancellationToken cancellationToken) => Task.FromResult(AllowReopenCourse);

    public Task<bool> CanDeleteCourseAsync(long courseId, CancellationToken cancellationToken) => Task.FromResult(AllowDeleteCourse);

    public bool AllowPublishAssignment { get; set; } = true;
    public bool AllowUnpublishAssignment { get; set; } = true;
    public bool AllowDeleteAssignment { get; set; } = true;

    public Task<bool> CanPublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => Task.FromResult(AllowPublishAssignment);

    public Task<bool> CanUnpublishAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => Task.FromResult(AllowUnpublishAssignment);

    public Task<bool> CanDeleteAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken) => Task.FromResult(AllowDeleteAssignment);

    public Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ActivatedCourseId = courseId;
        ActivatedEnrollmentId = enrollmentId;
        return Task.FromResult(AllowActivation);
    }

    public bool AllowCompleteEnrollment { get; set; } = true;
    public bool AllowRejectEnrollment { get; set; } = true;
    public bool AllowDeleteEnrollment { get; set; } = true;

    public Task<bool> CanCompleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => Task.FromResult(AllowCompleteEnrollment);

    public Task<bool> CanRejectEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => Task.FromResult(AllowRejectEnrollment);

    public Task<bool> CanDeleteEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken) => Task.FromResult(AllowDeleteEnrollment);

    public bool AllowPublishModule { get; set; } = true;
    public bool AllowUnpublishModule { get; set; } = true;
    public bool AllowEvaluateModule { get; set; } = true;

    public Task<bool> CanPublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => Task.FromResult(AllowPublishModule);

    public Task<bool> CanUnpublishModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => Task.FromResult(AllowUnpublishModule);

    public Task<bool> CanEvaluateModuleAsync(long courseId, long moduleId, CancellationToken cancellationToken) => Task.FromResult(AllowEvaluateModule);

    public bool AllowSubmit { get; set; } = true;
    public bool AllowGrade { get; set; } = true;
    public bool AllowPost { get; set; } = true;
    public bool AllowView { get; set; } = true;
    public long? SubmittedCourseId { get; private set; }
    public long? SubmittedAssignmentId { get; private set; }
    public long? GradedCourseId { get; private set; }
    public long? GradedAssignmentId { get; private set; }
    public long? GradedSubmissionId { get; private set; }
    public long? PostedCourseId { get; private set; }
    public long? PostedAssignmentId { get; private set; }
    public long? PostedSubmissionId { get; private set; }
    public long? ViewedCourseId { get; private set; }
    public long? ViewedAssignmentId { get; private set; }

    public Task<bool> CanSubmitAssignmentAsync(long courseId, long assignmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SubmittedCourseId = courseId;
        SubmittedAssignmentId = assignmentId;
        return Task.FromResult(AllowSubmit);
    }

    public Task<bool> CanGradeSubmissionAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        GradedCourseId = courseId;
        GradedAssignmentId = assignmentId;
        GradedSubmissionId = submissionId;
        return Task.FromResult(AllowGrade);
    }

    public Task<bool> CanPostGradeAsync(long courseId, long assignmentId, long submissionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PostedCourseId = courseId;
        PostedAssignmentId = assignmentId;
        PostedSubmissionId = submissionId;
        return Task.FromResult(AllowPost);
    }

    public Task<bool> CanViewPublishedGradeAsync(long courseId, long assignmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ViewedCourseId = courseId;
        ViewedAssignmentId = assignmentId;
        return Task.FromResult(AllowView);
    }
}

internal sealed class TestCourseRepository(Course? course) : ICourseWorkflowRepository
{
    public Task<Course?> FindForPublishingAsync(long courseId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(course);
    }
}

internal sealed class TestEnrollmentRepository(Enrollment? enrollment) : IEnrollmentWorkflowRepository
{
    public Task<Enrollment?> FindForActivationAsync(long enrollmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(enrollment);
    }
}

internal sealed class TestAssignmentWorkflowRepository(AssignmentWorkflowTarget? target) : IAssignmentWorkflowRepository
{
    public Task<AssignmentWorkflowTarget?> FindForLifecycleAsync(long assignmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(target);
    }
}

internal sealed class TestModuleWorkflowRepository(ContextModule? module) : IModuleWorkflowRepository
{
    public Task<ContextModule?> FindForLifecycleAsync(long moduleId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(module);
    }
}

internal sealed class TestSubmissionRepository : ISubmissionWorkflowRepository
{
    public AssignmentSubmissionTarget? AssignmentTarget { get; set; }
    public SubmissionWorkflowTarget? GradingTarget { get; set; }
    public SubmissionWorkflowTarget? PostingTarget { get; set; }
    public AssignmentSubmissionTarget? GradeViewTarget { get; set; }
    public Submission? StudentSubmission { get; set; }
    public long? RequestedStudentId { get; private set; }

    public Task<AssignmentSubmissionTarget?> FindAssignmentForSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequestedStudentId = studentId;
        return Task.FromResult(AssignmentTarget);
    }

    public Task<SubmissionWorkflowTarget?> FindSubmissionForGradingAsync(long submissionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GradingTarget);
    }

    public Task<SubmissionWorkflowTarget?> FindSubmissionForPostingAsync(long submissionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(PostingTarget);
    }

    public Task<AssignmentSubmissionTarget?> FindAssignmentForGradeViewAsync(long assignmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GradeViewTarget);
    }

    public Task<Submission?> FindStudentSubmissionAsync(long assignmentId, long studentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequestedStudentId = studentId;
        return Task.FromResult(StudentSubmission);
    }
}

internal static class WorkflowFixtures
{
    public static Course Course() => new()
    {
        AccountId = 1,
        RootAccountId = 1,
        EnrollmentTermId = 1,
        Name = "Course",
        CourseCode = "COURSE",
        Uuid = "course-1",
        Account = new Account { RootAccountId = 1 },
        RootAccount = new Account(),
        EnrollmentTerm = new EnrollmentTerm { RootAccountId = 1 }
    };

    public static StudentEnrollment Enrollment() => new()
    {
        UserId = 2,
        CourseId = 9,
        CourseSectionId = 3,
        RootAccountId = 1,
        RoleId = 4,
        Course = Course(),
        CourseSection = new CourseSection { CourseId = 9, RootAccountId = 1 },
        Role = new Role { BaseRoleType = RoleBaseType.StudentEnrollment }
    };

    public static Assignment Assignment() => new()
    {
        ContextId = 9,
        ContextType = "Course",
        Title = "Essay",
        GradingType = "points",
        PointsPossible = 10,
        SubmissionTypes = "online_text_entry"
    };

    public static Submission Submission(Assignment assignment, long studentId = 7) => new()
    {
        AssignmentId = 42,
        UserId = studentId,
        CourseId = 9,
        Assignment = assignment,
        Course = Course()
    };

    public static void AcceptSubmission(Submission submission, Assignment assignment, DateTimeOffset now)
    {
        var result = SubmissionGradingService.Submit(
            submission,
            assignment,
            new DomainActor(DomainCapability.Submit),
            now);

        if (!result.IsValid)
            throw new InvalidOperationException(string.Join("; ", result.Errors));
    }
}
