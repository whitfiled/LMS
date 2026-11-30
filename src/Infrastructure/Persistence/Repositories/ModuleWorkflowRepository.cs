/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Domain.Modules;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class ModuleWorkflowRepository(LmsDbContext dbContext) : IModuleWorkflowRepository
{
    public Task<ContextModule?> FindForLifecycleAsync(long moduleId, CancellationToken cancellationToken) =>
        dbContext.ContextModules
            .Include(module => module.Items)
            .SingleOrDefaultAsync(module => module.Id == moduleId, cancellationToken);
}
