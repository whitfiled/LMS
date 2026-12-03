/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.AspNetCore.Components;

namespace Lms.UI.Features.NavigationHeader;

internal static class NavigationIcon
{
    public static string Style(NavigationManager navigation, string name)
    {
        var path = $"_content/Lms.UI/images/icons/navigation/{Uri.EscapeDataString(name)}.svg";
        var address = navigation.ToAbsoluteUri(path).AbsoluteUri.Replace("'", "%27", StringComparison.Ordinal);
        return $"--navigation-icon: url('{address}')";
    }
}
