/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Contracts.Preferences;

public sealed record NavigationPreferenceResponse(bool CollapseGlobalNav);

public sealed record UpdateNavigationPreferenceRequest(bool? CollapseGlobalNav);
