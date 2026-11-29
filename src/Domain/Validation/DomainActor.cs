namespace Domain.Validation;

[Flags]
public enum DomainCapability
{
    None = 0,
    Submit = 1,
    Grade = 2,
    PostGrades = 4,
    ViewPublishedGrades = 8,
    ViewUnpublishedGrades = 16
}

public readonly record struct DomainActor(DomainCapability Capabilities)
{
    public bool Has(DomainCapability capability) => (Capabilities & capability) == capability;
}
