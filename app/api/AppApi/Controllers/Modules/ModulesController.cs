/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Modules;

[ApiController]
[Route("api/modules")]
public sealed class ModulesController(PublishModuleWorkflow publish, UnpublishModuleWorkflow unpublish) : ControllerBase
{
    [HttpPost("{moduleId:long}/publish")]
    public async Task<IActionResult> Publish(long moduleId, CancellationToken cancellationToken) =>
        this.ToActionResult(await publish.ExecuteAsync(new(moduleId), cancellationToken));

    [HttpPost("{moduleId:long}/unpublish")]
    public async Task<IActionResult> Unpublish(long moduleId, CancellationToken cancellationToken) =>
        this.ToActionResult(await unpublish.ExecuteAsync(new(moduleId), cancellationToken));
}
