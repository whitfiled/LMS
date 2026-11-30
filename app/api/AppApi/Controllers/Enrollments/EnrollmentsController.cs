/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Contracts.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Enrollments;

[ApiController]
[Route("api/enrollments")]
public sealed class EnrollmentsController(ActivateEnrollmentWorkflow activateEnrollmentWorkflow) : ControllerBase
{
    [HttpPost("{enrollmentId:long}/activate")]
    public async Task<IActionResult> Activate(long enrollmentId, CancellationToken cancellationToken)
    {
        var result = await activateEnrollmentWorkflow.ExecuteAsync(new ActivateEnrollmentRequest(enrollmentId), cancellationToken);

        return result.FailureKind switch
        {
            WorkflowFailureKind.None => Ok(result.Value),
            WorkflowFailureKind.NotFound => NotFound(result.Errors),
            WorkflowFailureKind.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result.Errors),
            _ => BadRequest(result.Errors)
        };
    }
}
