/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.Assignments;
using Application.Tests;
using Application.Workflows;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Api.Tests;

public sealed class AssignmentsControllerTests
{
    [Fact]
    public async Task Unpublish_returns_success_and_saves()
    {
        var assignment = WorkflowFixtures.Assignment();
        var repository = new TestAssignmentWorkflowRepository(new(assignment, 9));
        var persistence = new TestPersistence();
        var user = new TestCurrentUser(7);
        var authorization = new TestAuthorization();
        var clock = new FixedTimeProvider(DateTimeOffset.UnixEpoch);
        var controller = new AssignmentsController(new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock));

        var result = await controller.Unpublish(42, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Denied_delete_returns_forbidden_and_does_not_save()
    {
        var repository = new TestAssignmentWorkflowRepository(new(WorkflowFixtures.Assignment(), 9));
        var persistence = new TestPersistence();
        var user = new TestCurrentUser(7);
        var authorization = new TestAuthorization { AllowDeleteAssignment = false };
        var clock = new FixedTimeProvider(DateTimeOffset.UnixEpoch);
        var controller = new AssignmentsController(new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock));

        var result = Assert.IsType<ObjectResult>(await controller.Delete(42, CancellationToken.None));

        Assert.Equal(403, result.StatusCode);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Missing_assignment_returns_not_found()
    {
        var repository = new TestAssignmentWorkflowRepository(null);
        var persistence = new TestPersistence();
        var user = new TestCurrentUser(7);
        var authorization = new TestAuthorization();
        var clock = new FixedTimeProvider(DateTimeOffset.UnixEpoch);
        var controller = new AssignmentsController(new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock), new(repository, persistence, user, authorization, clock));

        Assert.IsType<NotFoundObjectResult>(await controller.Publish(42, CancellationToken.None));
    }
}
