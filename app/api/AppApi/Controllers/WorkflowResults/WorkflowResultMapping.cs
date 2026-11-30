/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using Contracts.Workflows;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.WorkflowResults;

internal static class WorkflowResultMapping
{
    public static IActionResult ToActionResult<T>(this ControllerBase controller, WorkflowResult<T> result) => result.FailureKind switch
    {
        WorkflowFailureKind.None => controller.Ok(result.Value),
        WorkflowFailureKind.NotFound => controller.NotFound(result.Errors),
        WorkflowFailureKind.Forbidden => controller.StatusCode(StatusCodes.Status403Forbidden, result.Errors),
        WorkflowFailureKind.DomainRejected => controller.BadRequest(result.Errors),
        _ => throw new InvalidOperationException("Unknown workflow result.")
    };
}
