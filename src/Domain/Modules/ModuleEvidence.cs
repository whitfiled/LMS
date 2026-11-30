namespace Domain.Modules;

public sealed record ModuleItemEvidence(
    long ItemId,
    bool Completed,
    double? Score = null,
    double? Percentage = null);

public sealed record ModulePrerequisiteEvidence(long PrerequisiteModuleId, bool Completed);

public sealed record ModuleEvaluationResult(
    bool IsUnlocked,
    bool IsComplete,
    IReadOnlyList<long> LockedItemIds,
    IReadOnlyList<long> AccessibleItemIds,
    IReadOnlyList<string> Errors);
