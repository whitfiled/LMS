using Contracts.Workflows;

namespace Application.Workflows;

public sealed class PublishCourseWorkflow
{
    private readonly ICourseWorkflowRepository _repository;
    private readonly IWorkflowPersistence _persistence;
    private readonly ITrustedCurrentUser _currentUser;
    private readonly IResourceAuthorization _authorization;
    private readonly TimeProvider _timeProvider;

    public PublishCourseWorkflow(ICourseWorkflowRepository repository, IWorkflowPersistence persistence, ITrustedCurrentUser currentUser, IResourceAuthorization authorization, TimeProvider timeProvider)
    {
        _repository = repository;
        _persistence = persistence;
        _currentUser = currentUser;
        _authorization = authorization;
        _timeProvider = timeProvider;
    }

    public async Task<WorkflowResult<PublishCourseResponse>> ExecuteAsync(PublishCourseRequest request, CancellationToken cancellationToken)
    {
        var course = await _repository.FindForPublishingAsync(request.CourseId, cancellationToken);
        if (course is null)
            return WorkflowResult<PublishCourseResponse>.NotFound("Course was not found.");
        if (_currentUser.UserId is null || !await _authorization.CanPublishCourseAsync(request.CourseId, cancellationToken))
            return WorkflowResult<PublishCourseResponse>.Forbidden("The current user cannot publish this course.");
        if (course.Account is null || course.RootAccount is null || course.EnrollmentTerm is null)
            return WorkflowResult<PublishCourseResponse>.DomainRejected(["Course account, root account, and enrollment term are required."]);
        if (!course.TryPublish(out var error))
            return WorkflowResult<PublishCourseResponse>.DomainRejected([error]);

        course.UpdatedAt = _timeProvider.GetUtcNow();
        await _persistence.SaveChangesAsync(cancellationToken);
        return WorkflowResult<PublishCourseResponse>.Success(new PublishCourseResponse(request.CourseId, course.WorkflowState.ToString(), course.UpdatedAt));
    }
}
