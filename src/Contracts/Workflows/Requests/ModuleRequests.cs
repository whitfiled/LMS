/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Workflows;

public sealed record PublishModuleRequest(long ModuleId);

public sealed record UnpublishModuleRequest(long ModuleId);

public sealed record ModulePrerequisiteEvidenceRequest(long PrerequisiteModuleId, bool Completed);

public sealed record ModuleItemEvidenceRequest(long ItemId, bool Completed, double? Score = null, double? Percentage = null);

public sealed record EvaluateModuleRequest(
    long ModuleId,
    IReadOnlyList<ModulePrerequisiteEvidenceRequest> Prerequisites,
    IReadOnlyList<ModuleItemEvidenceRequest> Items);
