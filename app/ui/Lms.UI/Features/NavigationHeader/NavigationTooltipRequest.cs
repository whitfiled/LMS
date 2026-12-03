/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.AspNetCore.Components;

namespace Lms.UI.Features.NavigationHeader;

public sealed record NavigationTooltipRequest(ElementReference Anchor, string Label);
