using System.Collections.Concurrent;

namespace Domain.Accessibility;

public abstract class Rule
{
    private static readonly ConcurrentDictionary<string, Rule> RegistryStore = new(StringComparer.OrdinalIgnoreCase);
    protected Rule(string id, string? category = null) { Id = id; Category = category ?? "content"; RegistryStore.TryAdd(id, this); }
    public string Id { get; }
    public string Category { get; }
    public virtual bool Test(AccessibilityNode element) => false;
    public virtual FormField? Form(AccessibilityNode element) => null;
    public virtual bool GenerateFix(AccessibilityNode element) => false;
    public virtual bool Fix(AccessibilityNode element, string value) => false;
    public virtual string DisplayName => Id;
    public virtual string Message => DisplayName;
    public virtual string Why => "This content does not meet the accessibility requirement.";
    public virtual string IssuePreview(AccessibilityNode element) => element.ToString();
    public static IReadOnlyCollection<Rule> Registry => RegistryStore.Values.ToArray();
    public static Rule? Find(string id) => RegistryStore.TryGetValue(id, out var rule) ? rule : null;
}

