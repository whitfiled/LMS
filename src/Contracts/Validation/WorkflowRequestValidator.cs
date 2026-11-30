/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

namespace Contracts.Validation;

public static class WorkflowRequestValidator
{
    public static RequestValidationResult PositiveIdentifier(long value, string name) =>
        value > 0 ? RequestValidationResult.Valid : RequestValidationResult.Invalid($"{name} id is required.");
}
