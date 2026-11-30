/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishModuleResponse(long ModuleId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record UnpublishModuleResponse(long ModuleId, string WorkflowState, DateTimeOffset UpdatedAt);

public sealed record EvaluateModuleResponse(
    long ModuleId,
    bool IsUnlocked,
    bool IsComplete,
    IReadOnlyList<long> LockedItemIds,
    IReadOnlyList<long> AccessibleItemIds,
    IReadOnlyList<string> Errors);
