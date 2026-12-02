using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Accessibility.Concerns
{
    public interface IAccessibilityCheckable
    {
        string ScannableContent { get; }
        string ScannableDisplayName { get; }
        string ScannableResourceType { get; }
        string ScannableWorkflowState { get; }
        bool IsScannable { get; }
        bool ExceedsScanLimit(int maximumSize);
    }
}
