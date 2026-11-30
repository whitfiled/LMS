using Application.Workflows;
using Domain.Accounts;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Roles;
using Domain.Terms;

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
    public CancellationToken LastToken { get; private set; }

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

    public Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ActivatedCourseId = courseId;
        ActivatedEnrollmentId = enrollmentId;
        return Task.FromResult(AllowActivation);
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
}
