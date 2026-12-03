/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Lms.UI.Features.NavigationHeader;

public partial class SideNav : ComponentBase, IAsyncDisposable
{
    [Parameter, EditorRequired] public string DisplayName { get; set; } = string.Empty;
    [Parameter] public string? AvatarUrl { get; set; }
    [Parameter] public string? LogoUrl { get; set; }
    [Parameter] public RenderFragment? AdminTrayContent { get; set; }
    [Parameter] public EventCallback OnSignOut { get; set; }
    [Parameter] public string? SignOutError { get; set; }
    [Parameter] public bool IsMinimized { get; set; }
    [Parameter] public bool CanChangePreference { get; set; } = true;
    [Parameter] public bool IsSavingPreference { get; set; }
    [Parameter] public EventCallback<bool> OnMinimizedChanged { get; set; }
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private IJSRuntime JavaScript { get; set; } = null!;

    private string? ActiveTray { get; set; }
    private bool LogoLoadFailed { get; set; }
    private bool AvatarLoadFailed { get; set; }
    private string? LastLogoUrl { get; set; }
    private string? LastAvatarUrl { get; set; }
    private bool IsTrayOpen => ActiveTray is not null;
    private bool FocusTray { get; set; }
    private ElementReference AccountButton { get; set; }
    private ElementReference AccountTooltipAnchor { get; set; }
    private ElementReference Tray { get; set; }
    private ElementReference TrayTrigger { get; set; }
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

    private void HandleLogoError() => LogoLoadFailed = true;

    private void HandleAvatarError() => AvatarLoadFailed = true;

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

    private Task ToggleMinimizedAsync() => OnMinimizedChanged.InvokeAsync(!IsMinimized);

    private Task ToggleAccountAsync() => ToggleTrayAsync("Account", AccountButton);

    private async Task ToggleTrayAsync(string tray, ElementReference trigger)
    {
        HideTooltip();

        if (ActiveTray == tray)
        {
            await CloseTrayAsync();
            return;
        }

        ActiveTray = tray;
        TrayTrigger = trigger;
        FocusTray = true;
    }

    private async Task CloseTrayAsync()
    {
        ActiveTray = null;
        FocusTray = false;
        await TrayTrigger.FocusAsync();
    }

    private async Task HandleKeyDownAsync(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
            HideTooltip();

        if (args.Key == "Escape" && IsTrayOpen)
            await CloseTrayAsync();
    }

    protected override void OnInitialized() => Navigation.LocationChanged += HandleLocationChanged;

    private void HandleLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        ActiveTray = null;
        FocusTray = false;
        HideTooltip();
        _ = InvokeAsync(StateHasChanged);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (FocusTray)
        {
            FocusTray = false;
            await Tray.FocusAsync();
        }
    }

    protected override void OnParametersSet()
    {
        if (LogoUrl != LastLogoUrl)
        {
            LastLogoUrl = LogoUrl;
            LogoLoadFailed = false;
        }

        if (AvatarUrl != LastAvatarUrl)
        {
            LastAvatarUrl = AvatarUrl;
            AvatarLoadFailed = false;
        }

        if (!IsMinimized)
            HideTooltip();
    }

    public async ValueTask DisposeAsync()
    {
        Navigation.LocationChanged -= HandleLocationChanged;

        if (TooltipModule is not null)
            await TooltipModule.DisposeAsync();
    }
}
