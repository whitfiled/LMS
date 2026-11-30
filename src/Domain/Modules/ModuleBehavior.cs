using Domain.Validation;

namespace Domain.Modules;

public static class ModuleBehavior
{
    private static readonly HashSet<string> SupportedRequirementTypes =
        ["must_complete", "min_score", "min_percentage"];

    public static DomainValidationResult Validate(ContextModule module)
    {
        var errors = new List<string>();
        var items = module.Items.ToList();
        var prerequisites = module.Prerequisites.ToList();
        var requirements = module.CompletionRequirements.ToList();
        if (module.Id <= 0) errors.Add("Module id is required.");
        if (module.ContextId <= 0 || !string.Equals(module.ContextType, "Course", StringComparison.Ordinal)) errors.Add("Modules must be owned by a Course.");
        if (string.IsNullOrWhiteSpace(module.Name)) errors.Add("Module name is required.");
        if (module.UnlockAt.HasValue && module.UnlockAt < module.CreatedAt && module.CreatedAt != default) errors.Add("Module unlock time cannot be before creation time.");
        if (items.Any(item => item.Id <= 0)) errors.Add("Every module item requires a positive id.");
        if (items.GroupBy(item => item.Id).Any(group => group.Count() > 1)) errors.Add("Module item ids must be unique.");
        if (items.GroupBy(item => item.Position).Any(group => group.Key is not null && group.Count() > 1)) errors.Add("Module item positions must be unique.");
        if (prerequisites.Any(item => item.Id <= 0 || item.PrerequisiteModuleId <= 0)) errors.Add("Every module prerequisite requires positive identities.");
        if (prerequisites.GroupBy(item => item.PrerequisiteModuleId).Any(group => group.Count() > 1)) errors.Add("Prerequisite module ids must be unique.");
        if (module.RequirementCount is < 0) errors.Add("RequirementCount cannot be negative.");

        var itemIds = items.Select(item => item.Id).ToHashSet();
        if (requirements.Any(requirement => requirement.Id <= 0 || !itemIds.Contains(requirement.Id))) errors.Add("Completion requirement ids must match module item ids.");
        if (requirements.GroupBy(requirement => requirement.Id).Any(group => group.Count() > 1)) errors.Add("Completion requirement ids must be unique.");
        if (requirements.Any(requirement => !SupportedRequirementTypes.Contains(requirement.Type))) errors.Add("Completion requirement type is unsupported; use must_complete, min_score, or min_percentage.");
        foreach (var requirement in requirements)
        {
            if (!itemIds.Contains(requirement.Id)) continue;
            var item = items.FirstOrDefault(item => item.Id == requirement.Id);

            if (item is null)
                continue;
            if (item.CompletionRequired == false) errors.Add("Optional module items cannot have completion requirements.");
            if (requirement.Type == "must_complete" && (requirement.MinScore.HasValue || requirement.MinPercentage.HasValue)) errors.Add("must_complete requirements cannot define numeric thresholds.");
            if (requirement.Type == "min_score" && (!IsFinite(requirement.MinScore) || requirement.MinPercentage.HasValue)) errors.Add("min_score requires one finite MinScore and no MinPercentage.");
            if (requirement.Type == "min_percentage" && (!IsFinite(requirement.MinPercentage) || requirement.MinScore.HasValue)) errors.Add("min_percentage requires one finite MinPercentage and no MinScore.");
        }
        if (module.RequirementCount is > 0 && module.RequirementCount > items.Count(item => item.CompletionRequired != false)) errors.Add("RequirementCount cannot exceed the number of required module items.");
        return DomainValidationResult.Failure(errors);
    }

    public static bool TryPublish(ContextModule module, out string error)
    {
        if (module.WorkflowState != ContextModuleWorkflowState.Unpublished) { error = "Only unpublished modules can be published."; return false; }
        var validation = Validate(module);
        if (!validation.IsValid) { error = validation.Errors[0]; return false; }
        module.WorkflowState = ContextModuleWorkflowState.Active;
        error = string.Empty;
        return true;
    }

    public static bool TryUnpublish(ContextModule module, out string error)
    {
        if (module.WorkflowState != ContextModuleWorkflowState.Active) { error = "Only active modules can be unpublished."; return false; }
        module.WorkflowState = ContextModuleWorkflowState.Unpublished;
        error = string.Empty;
        return true;
    }

    public static ModuleEvaluationResult Evaluate(ContextModule module, IEnumerable<ModulePrerequisiteEvidence> prerequisites, IEnumerable<ModuleItemEvidence> itemEvidence, DateTimeOffset now)
    {
        var items = module.Items.ToList();
        var errors = Validate(module).Errors.ToList();
        var itemIds = items.Select(item => item.Id).Where(id => id > 0).Distinct().ToList();
        if (prerequisites.GroupBy(item => item.PrerequisiteModuleId).Any(group => group.Count() > 1)) errors.Add("Prerequisite evidence contains duplicate module ids.");
        if (itemEvidence.GroupBy(item => item.ItemId).Any(group => group.Count() > 1)) errors.Add("Module item evidence contains duplicate item ids.");
        if (prerequisites.Any(item => item.PrerequisiteModuleId <= 0)) errors.Add("Prerequisite evidence requires positive module ids.");
        if (itemEvidence.Any(item => item.ItemId <= 0 || !itemIds.Contains(item.ItemId))) errors.Add("Module item evidence must identify an item in the module.");
        if (errors.Count > 0) return new ModuleEvaluationResult(false, false, itemIds, [], errors);

        var prerequisiteMap = prerequisites.ToDictionary(item => item.PrerequisiteModuleId);
        var unlocked = module.WorkflowState == ContextModuleWorkflowState.Active && (!module.UnlockAt.HasValue || now >= module.UnlockAt.Value) && module.Prerequisites.All(item => prerequisiteMap.TryGetValue(item.PrerequisiteModuleId, out var evidence) && evidence.Completed);
        var evidenceMap = itemEvidence.ToDictionary(item => item.ItemId);
        var orderedItems = items.OrderBy(item => item.Position ?? int.MaxValue).ThenBy(item => item.Id).ToList();
        foreach (var requirement in module.CompletionRequirements)
        {
            if (!evidenceMap.TryGetValue(requirement.Id, out var evidence))
                continue;
            if (requirement.Type == "min_score" && evidence.Score.HasValue && !double.IsFinite(evidence.Score.Value))
                errors.Add("min_score evidence must be finite.");
            if (requirement.Type == "min_percentage" && evidence.Percentage.HasValue && !double.IsFinite(evidence.Percentage.Value))
                errors.Add("min_percentage evidence must be finite.");
        }
        if (errors.Count > 0)
            return new ModuleEvaluationResult(false, false, itemIds, [], errors);
        var completion = orderedItems.ToDictionary(item => item.Id, item => IsItemComplete(item, module.CompletionRequirements, evidenceMap));
        var requiredItems = orderedItems.Where(item => item.CompletionRequired != false).ToList();
        var completedRequiredCount = requiredItems.Count(item => completion[item.Id]);
        var requiredCount = module.RequirementCount is null or 0 ? requiredItems.Count : module.RequirementCount.Value;
        var complete = unlocked && completedRequiredCount >= requiredCount;
        var locked = new List<long>();
        var accessible = new List<long>();
        if (!unlocked) locked.AddRange(orderedItems.Select(item => item.Id));
        else if (module.RequireSequentialProgress == true)
        {
            var lockFollowingUnfinished = false;
            foreach (var item in orderedItems)
            {
                if (item.CompletionRequired == false)
                {
                    accessible.Add(item.Id);
                    continue;
                }

                if (completion[item.Id] && !lockFollowingUnfinished)
                {
                    accessible.Add(item.Id);
                    continue;
                }

                if (!completion[item.Id] && !lockFollowingUnfinished)
                {
                    accessible.Add(item.Id);
                    lockFollowingUnfinished = true;
                    continue;
                }

                locked.Add(item.Id);
            }
        }
        else accessible.AddRange(orderedItems.Select(item => item.Id));
        return new ModuleEvaluationResult(unlocked, complete, locked, accessible, errors);
    }

    private static bool IsItemComplete(ModuleItem item, IEnumerable<ModuleCompletionRequirement> requirements, IReadOnlyDictionary<long, ModuleItemEvidence> evidence)
    {
        if (item.CompletionRequired == false) return true;
        if (!evidence.TryGetValue(item.Id, out var itemEvidence) || !itemEvidence.Completed) return false;
        var requirement = requirements.SingleOrDefault(requirement => requirement.Id == item.Id);
        return requirement is null || requirement.Type switch
        {
            "must_complete" => true,
            "min_score" => IsFinite(itemEvidence.Score) && itemEvidence.Score >= requirement.MinScore,
            "min_percentage" => IsFinite(itemEvidence.Percentage) && itemEvidence.Percentage >= requirement.MinPercentage,
            _ => false
        };
    }

    private static bool IsFinite(double? value) => value.HasValue && double.IsFinite(value.Value);
}
