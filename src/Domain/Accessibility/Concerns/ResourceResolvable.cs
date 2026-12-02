namespace Domain.Accessibility.Concerns;

public abstract class ResourceResolvable
{
    private IAccessibilityCheckable? _resource;

    public IAccessibilityCheckable Resource
    {
        get => _resource ??= ResolveResource();
        set => _resource = value;
    }

    protected abstract IAccessibilityCheckable Context { get; }

    private IAccessibilityCheckable ResolveResource()
    {
        return Context;
    }
}