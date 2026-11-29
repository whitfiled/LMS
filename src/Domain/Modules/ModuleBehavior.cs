using Domain.Validation;

namespace Domain.Modules;

public static class ModuleBehavior
{
    public static DomainValidationResult Validate(ContextModule module)
    {
        var errors = new List<string>();
        if (module.ContextId <= 0 || !string.Equals(module.ContextType, "Course", StringComparison.Ordinal))
            errors.Add("Modules must be owned by a Course.");
        if (string.IsNullOrWhiteSpace(module.Name))
            errors.Add("Module name is required.");
        if (module.UnlockAt.HasValue && module.UnlockAt < module.CreatedAt && module.CreatedAt != default)
            errors.Add("Module unlock time cannot be before creation time.");
        if (module.Items.GroupBy(item => item.Position).Any(group => group.Key is not null && group.Count() > 1))
            errors.Add("Module item positions must be unique.");
        return DomainValidationResult.Failure(errors);
    }

    public static bool TryPublish(ContextModule module, out string error)
    {
        if (module.WorkflowState != ContextModuleWorkflowState.Unpublished)
        {
            error = "Only unpublished modules can be published.";
            return false;
        }
        var validation = Validate(module);
        if (!validation.IsValid)
        {
            error = validation.Errors[0];
            return false;
        }
        module.WorkflowState = ContextModuleWorkflowState.Active;
        error = string.Empty;
        return true;
    }

    public static bool TryUnpublish(ContextModule module, out string error)
    {
        if (module.WorkflowState != ContextModuleWorkflowState.Active)
        {
            error = "Only active modules can be unpublished.";
            return false;
        }
        module.WorkflowState = ContextModuleWorkflowState.Unpublished;
        error = string.Empty;
        return true;
    }

    public static ModuleEvaluationResult Evaluate(
        ContextModule module,
        IEnumerable<ModulePrerequisiteEvidence> prerequisites,
        IEnumerable<ModuleItemEvidence> itemEvidence,
        DateTimeOffset now)
    {
        var errors = new List<string>();
        var prerequisiteMap = prerequisites.ToDictionary(item => item.Name, StringComparer.Ordinal);
        var unlocked = module.WorkflowState == ContextModuleWorkflowState.Active &&
            (!module.UnlockAt.HasValue || now >= module.UnlockAt) &&
            module.Prerequisites.All(item => prerequisiteMap.TryGetValue(item.Name, out var evidence) && evidence.Completed);
        if (!unlocked)
            errors.Add("Module prerequisites or unlock time are not satisfied.");

        var evidenceMap = itemEvidence.ToDictionary(item => item.ItemId);
        var orderedItems = module.Items.OrderBy(item => item.Position ?? int.MaxValue).ThenBy(item => item.Id).ToList();
        var locked = new List<long>();
        var allComplete = unlocked;
        foreach (var item in orderedItems)
        {
            var itemId = item.Id > 0 ? item.Id : item.ContentId ?? 0;
            var itemComplete = evidenceMap.TryGetValue(itemId, out var evidence) &&
                SatisfiesRequirements(item, module.CompletionRequirements, evidence);
            if (module.RequireSequentialProgress == true && locked.Count > 0)
                itemComplete = false;
            if (!itemComplete)
            {
                locked.Add(itemId);
                allComplete = false;
            }
        }
        return new ModuleEvaluationResult(unlocked, allComplete, locked, errors);
    }

    private static bool SatisfiesRequirements(ModuleItem item, IEnumerable<ModuleCompletionRequirement> requirements, ModuleItemEvidence evidence)
    {
        if (!evidence.Completed)
            return false;
        var relevant = requirements.Where(requirement => string.Equals(requirement.Type, item.ContentType, StringComparison.Ordinal) ||
            string.Equals(requirement.Type, "must_complete", StringComparison.Ordinal));
        return relevant.All(requirement =>
            (!requirement.MinScore.HasValue || evidence.Score >= requirement.MinScore) &&
            (!requirement.MinPercentage.HasValue || evidence.Percentage >= requirement.MinPercentage));
    }
}
