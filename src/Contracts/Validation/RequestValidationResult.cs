/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Validation;

public sealed record RequestValidationResult(IReadOnlyList<string> Errors)
{
    public bool IsValid => Errors.Count == 0;

    public static RequestValidationResult Valid { get; } = new([]);

    public static RequestValidationResult Invalid(params string[] errors) => new(errors);
}
