/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Contracts.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Courses;

[ApiController]
[Route("api/courses")]
public sealed class CoursesController(PublishCourseWorkflow publishCourseWorkflow) : ControllerBase
{
    [HttpPost("{courseId:long}/publish")]
    public async Task<IActionResult> Publish(long courseId, CancellationToken cancellationToken)
    {
        var result = await publishCourseWorkflow.ExecuteAsync(new PublishCourseRequest(courseId), cancellationToken);

        return result.FailureKind switch
        {
            WorkflowFailureKind.None => Ok(result.Value),
            WorkflowFailureKind.NotFound => NotFound(result.Errors),
            WorkflowFailureKind.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result.Errors),
            _ => BadRequest(result.Errors)
        };
    }
}
