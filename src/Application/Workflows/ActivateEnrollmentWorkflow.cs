using Contracts.Workflows;

namespace Application.Workflows;

public sealed class ActivateEnrollmentWorkflow
{
    private readonly IEnrollmentWorkflowRepository _repository;
    private readonly IWorkflowPersistence _persistence;
    private readonly ITrustedCurrentUser _currentUser;
    private readonly IResourceAuthorization _authorization;
    private readonly TimeProvider _timeProvider;

    public ActivateEnrollmentWorkflow(IEnrollmentWorkflowRepository repository, IWorkflowPersistence persistence, ITrustedCurrentUser currentUser, IResourceAuthorization authorization, TimeProvider timeProvider)
    {
        _repository = repository;
        _persistence = persistence;
        _currentUser = currentUser;
        _authorization = authorization;
        _timeProvider = timeProvider;
    }

    public async Task<WorkflowResult<ActivateEnrollmentResponse>> ExecuteAsync(ActivateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var enrollment = await _repository.FindForActivationAsync(request.EnrollmentId, cancellationToken);
        if (enrollment is null)
            return WorkflowResult<ActivateEnrollmentResponse>.NotFound("Enrollment was not found.");
        if (_currentUser.UserId is null || !await _authorization.CanActivateEnrollmentAsync(enrollment.CourseId, request.EnrollmentId, cancellationToken))
            return WorkflowResult<ActivateEnrollmentResponse>.Forbidden("The current user cannot activate this enrollment.");
        if (enrollment.Course is null || enrollment.CourseSection is null || enrollment.Role is null)
            return WorkflowResult<ActivateEnrollmentResponse>.DomainRejected(["Enrollment course, course section, and role are required."]);
        if (!enrollment.TryActivate(out var error))
            return WorkflowResult<ActivateEnrollmentResponse>.DomainRejected([error]);

        enrollment.UpdatedAt = _timeProvider.GetUtcNow();
        await _persistence.SaveChangesAsync(cancellationToken);
        return WorkflowResult<ActivateEnrollmentResponse>.Success(new ActivateEnrollmentResponse(request.EnrollmentId, enrollment.WorkflowState.ToString(), enrollment.UpdatedAt));
    }
}
