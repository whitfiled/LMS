/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Domain.Modules;

namespace Application.Workflows;

public interface IModuleWorkflowRepository
{
    Task<ContextModule?> FindForLifecycleAsync(long moduleId, CancellationToken cancellationToken);
}
