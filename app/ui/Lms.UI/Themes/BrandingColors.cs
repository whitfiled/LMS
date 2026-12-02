/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Lms.UI.Themes;

public static class BrandingColors
{
    public static IReadOnlyDictionary<string, string> Resolve(BrandingCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        return catalog.Groups
            .SelectMany(group => group.Variables)
            .Where(variable => string.Equals(variable.Type, "color", StringComparison.Ordinal))
            .ToDictionary(variable => variable.Name, variable => catalog.ResolveDefaultValue(variable.Name), StringComparer.Ordinal);
    }
}
