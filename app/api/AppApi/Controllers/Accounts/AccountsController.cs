/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Accounts;
using Contracts.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Accounts;

[ApiController]
[Authorize]
[Route("api/accounts")]
public sealed class AccountsController(ListAccountsWorkflow list, GetAccountWorkflow get, AssignAccountAdministratorWorkflow assign, ListAccountCoursesWorkflow courses) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] long? afterId, CancellationToken cancellationToken) =>
        this.ToActionResult(await list.ExecuteAsync(afterId, cancellationToken));

    [HttpGet("{accountId:long}")]
    public async Task<IActionResult> Show(long accountId, CancellationToken cancellationToken) =>
        this.ToActionResult(await get.ExecuteAsync(accountId, cancellationToken));

    [HttpGet("{accountId:long}/courses")]
    public async Task<IActionResult> Courses(long accountId, [FromQuery] long? afterId, CancellationToken cancellationToken) =>
        this.ToActionResult(await courses.ExecuteAsync(accountId, afterId, cancellationToken));

    [HttpPost("{accountId:long}/admins")]
    public async Task<IActionResult> AssignAdministrator(long accountId, [FromBody] AssignAccountAdministratorRequest request, CancellationToken cancellationToken) =>
        this.ToActionResult(await assign.ExecuteAsync(accountId, request, cancellationToken));
}
