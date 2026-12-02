/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using AppApi.Controllers.WorkflowResults;
using Application.Preferences;
using Contracts.Preferences;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppApi.Controllers.Preferences;

[ApiController]
[Authorize]
[Route("api/users/me/navigation-preference")]
public sealed class NavigationPreferencesController(GetNavigationPreferenceWorkflow get, UpdateNavigationPreferenceWorkflow update) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        this.ToActionResult(await get.ExecuteAsync(cancellationToken));

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateNavigationPreferenceRequest request, CancellationToken cancellationToken) =>
        this.ToActionResult(await update.ExecuteAsync(request, cancellationToken));
}
