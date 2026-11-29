namespace Domain.Validation;

public sealed class DomainValidationResult
{
    private DomainValidationResult(IReadOnlyList<string> errors)
    {
        Errors = errors;
    }

    public IReadOnlyList<string> Errors { get; }
    public bool IsValid => Errors.Count == 0;

    public static DomainValidationResult Success() => new(Array.Empty<string>());

    public static DomainValidationResult Failure(IEnumerable<string> errors) =>
        new(errors.Where(error => !string.IsNullOrWhiteSpace(error)).ToArray());
}
