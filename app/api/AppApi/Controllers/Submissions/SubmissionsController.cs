/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Workflows;
using Contracts.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Submissions;

[ApiController]
[Route("api")]
public sealed class SubmissionsController(SubmitAssignmentWorkWorkflow submit, GradeSubmissionWorkflow grade, PostGradeWorkflow post) : ControllerBase
{
    [HttpPost("assignments/{assignmentId:long}/submissions")]
    public async Task<IActionResult> Submit(long assignmentId, [FromBody] SubmitWorkBody body, CancellationToken cancellationToken) =>
        this.ToActionResult(await submit.ExecuteAsync(new(assignmentId, body.Body, body.Url, body.SubmissionType), cancellationToken));

    [HttpPost("submissions/{submissionId:long}/grade")]
    public async Task<IActionResult> Grade(long submissionId, [FromBody] GradeSubmissionBody body, CancellationToken cancellationToken) =>
        this.ToActionResult(await grade.ExecuteAsync(new(submissionId, body.Score, body.Grade, body.Feedback), cancellationToken));

    [HttpPost("submissions/{submissionId:long}/post")]
    public async Task<IActionResult> Post(long submissionId, CancellationToken cancellationToken) =>
        this.ToActionResult(await post.ExecuteAsync(new(submissionId), cancellationToken));
}
