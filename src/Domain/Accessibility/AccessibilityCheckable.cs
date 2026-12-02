using Domain.Accessibility.Concerns;

namespace Domain.Accessibility;

public abstract class AccessibilityCheckable : IAccessibilityCheckable
{
    public virtual string ScannableContent => "";
    public virtual string ScannableDisplayName => GetType().Name;
    public virtual string ScannableResourceType => GetType().Name;
    public virtual string ScannableWorkflowState => "active";
    public virtual bool IsScannable => true;
    public virtual bool ExceedsScanLimit(int maximumSize) => ScannableContent.Length > maximumSize;
}

