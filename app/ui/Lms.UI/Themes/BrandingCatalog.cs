using Lms.UI.Themes.Models;

namespace Lms.UI.Themes;

public sealed class BrandingCatalog
{
    private readonly Dictionary<string, BrandingVariable> _variables;

    public IReadOnlyList<BrandingGroup> Groups { get; }

    public BrandingCatalog(IEnumerable<BrandingGroup> groups)
    {
        ArgumentNullException.ThrowIfNull(groups);

        Groups = groups.ToArray();

        _variables = Groups
            .SelectMany(group => group.Variables)
            .ToDictionary(variable => variable.Name, StringComparer.Ordinal);
    }

    public BrandingVariable GetVariable(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!_variables.TryGetValue(name, out var variable))
        {
            throw new KeyNotFoundException(
                $"Branding variable '{name}' was not found.");
        }

        return variable;
    }

    public string ResolveDefaultValue(string name)
    {
        var visitedNames = new HashSet<string>(StringComparer.Ordinal);

        while (true)
        {
            if (!visitedNames.Add(name))
            {
                throw new InvalidOperationException($"Circular branding reference detected at '{name}'.");
            }

            var variable = GetVariable(name);
            var value = variable.DefaultValue;

            if (!value.StartsWith('$'))
            {
                return value;
            }

            name = value[1..];
        }
    }
}
