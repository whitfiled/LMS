/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Lms.UI.Navigation;

public partial class GlobalNavigation : ComponentBase, IAsyncDisposable
{
    [Parameter, EditorRequired] public string DisplayName { get; set; } = string.Empty;
    [Parameter] public EventCallback OnSignOut { get; set; }
    [Parameter] public string? SignOutError { get; set; }
    [Parameter] public bool IsMinimized { get; set; }
    [Parameter] public bool CanChangePreference { get; set; } = true;
    [Parameter] public bool IsSavingPreference { get; set; }
    [Parameter] public EventCallback<bool> OnMinimizedChanged { get; set; }
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private IJSRuntime JavaScript { get; set; } = null!;

    private bool IsMobileOpen { get; set; }
    private bool IsAccountOpen { get; set; }
    private bool FocusAccountTray { get; set; }
    private ElementReference AccountButton { get; set; }
    private ElementReference AccountTooltipAnchor { get; set; }
    private ElementReference AccountTray { get; set; }
    private IJSObjectReference? TooltipModule { get; set; }
    private string? TooltipLabel { get; set; }
    private bool TooltipVisible { get; set; }
    private double[]? Position { get; set; }
    private long TooltipSequence { get; set; }

    private string Initials => string.Concat(DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => part[0])).ToUpperInvariant();
    private string CollapseIconStyle => IconStyle(IsMinimized ? "arrow-open-right" : "arrow-open-left");
    private string TooltipStyle => Position is null ? string.Empty :
        FormattableString.Invariant($"top: {Position[0]}px; left: {Position[1] + 8}px");

    private string IconStyle(string name) => NavigationIcon.Style(Navigation, name);

    private Task ShowAccountTooltipAsync() => ShowTooltipAsync(new NavigationTooltipRequest(AccountTooltipAnchor, "Account"));

    private async Task ShowTooltipAsync(NavigationTooltipRequest request)
    {
        if (!IsMinimized)
            return;

        var sequence = ++TooltipSequence;

        try
        {
            TooltipModule ??= await JavaScript.InvokeAsync<IJSObjectReference>("import", "./_content/Lms.UI/js/navigation-tooltip.js");
            var position = await TooltipModule.InvokeAsync<double[]>("getTooltipPosition", request.Anchor);

            if (sequence == TooltipSequence && IsMinimized && position.Length == 2)
            {
                Position = position;
                TooltipLabel = request.Label;
                TooltipVisible = true;
            }
        }
        catch (JSException)
        {
            HideTooltip();
        }
    }

    private void HideTooltip()
    {
        TooltipSequence++;
        TooltipVisible = false;
    }

    private void ToggleMobile() => IsMobileOpen = !IsMobileOpen;

    private Task ToggleMinimizedAsync() => OnMinimizedChanged.InvokeAsync(!IsMinimized);

    private void ToggleAccount()
    {
        IsAccountOpen = !IsAccountOpen;
        FocusAccountTray = IsAccountOpen;
    }

    private async Task CloseAccountAsync()
    {
        IsAccountOpen = false;
        await AccountButton.FocusAsync();
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
            HideTooltip();

        if (args.Key == "Escape" && IsAccountOpen)
            await CloseAccountAsync();
        else if (args.Key == "Escape")
            IsMobileOpen = false;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (FocusAccountTray)
        {
            FocusAccountTray = false;
            await AccountTray.FocusAsync();
        }
    }

    protected override void OnParametersSet()
    {
        if (!IsMinimized)
            HideTooltip();
    }

    public async ValueTask DisposeAsync()
    {
        if (TooltipModule is not null)
            await TooltipModule.DisposeAsync();
    }
}
