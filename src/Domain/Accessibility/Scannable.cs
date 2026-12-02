namespace Domain.Accessibility;

public static class Scannable
{
    public static bool AccessibilityAutomaticScanningEnabled(bool featureEnabled, bool? overrideValue = null) => overrideValue ?? featureEnabled;
    public static bool ShouldRunAccessibilityScan(bool enabled, bool contentChanged, bool excluded = false) => enabled && contentChanged && !excluded;
}

