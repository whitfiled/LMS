/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Assignments;

[ApiController]
[Route("api/assignments")]
public sealed class AssignmentsController(PublishAssignmentWorkflow publish, UnpublishAssignmentWorkflow unpublish, DeleteAssignmentWorkflow delete) : ControllerBase
{
    [HttpPost("{assignmentId:long}/publish")]
    public async Task<IActionResult> Publish(long assignmentId, CancellationToken cancellationToken) =>
        this.ToActionResult(await publish.ExecuteAsync(new(assignmentId), cancellationToken));

    [HttpPost("{assignmentId:long}/unpublish")]
    public async Task<IActionResult> Unpublish(long assignmentId, CancellationToken cancellationToken) =>
        this.ToActionResult(await unpublish.ExecuteAsync(new(assignmentId), cancellationToken));

    [HttpDelete("{assignmentId:long}")]
    public async Task<IActionResult> Delete(long assignmentId, CancellationToken cancellationToken) =>
        this.ToActionResult(await delete.ExecuteAsync(new(assignmentId), cancellationToken));
}
