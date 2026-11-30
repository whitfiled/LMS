using Domain.Courses;
using Domain.Enrollments;

namespace Application.Workflows;

public interface ICourseWorkflowRepository
{
    Task<Course?> FindForPublishingAsync(long courseId, CancellationToken cancellationToken);
}

public interface IEnrollmentWorkflowRepository
{
    Task<Enrollment?> FindForActivationAsync(long enrollmentId, CancellationToken cancellationToken);
}

public interface IWorkflowPersistence
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface ITrustedCurrentUser
{
    long? UserId { get; }
}

public interface IResourceAuthorization
{
    Task<bool> CanPublishCourseAsync(long courseId, CancellationToken cancellationToken);
    Task<bool> CanActivateEnrollmentAsync(long courseId, long enrollmentId, CancellationToken cancellationToken);
}
