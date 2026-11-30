/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Grades;

[ApiController]
[Route("api/assignments")]
public sealed class GradesController(GetMyPublishedGradeWorkflow getGrade) : ControllerBase
{
    [HttpGet("{assignmentId:long}/my-grade")]
    public async Task<IActionResult> GetMyGrade(long assignmentId, CancellationToken cancellationToken) =>
        this.ToActionResult(await getGrade.ExecuteAsync(new(assignmentId), cancellationToken));
}
