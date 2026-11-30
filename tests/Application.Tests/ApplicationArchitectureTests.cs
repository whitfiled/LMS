/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using System.Reflection;
using Xunit;

namespace Application.Tests;

public sealed class ApplicationArchitectureTests
{
    [Fact]
    public void ApplicationDoesNotReferenceInfrastructureOrApi()
    {
        var references = typeof(Application.Workflows.PublishCourseWorkflow).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain("Infrastructure", references);
        Assert.DoesNotContain("AppApi", references);
    }

    [Fact]
    public void ContractsDoesNotReferenceApplicationInfrastructureOrApi()
    {
        var references = typeof(Contracts.Workflows.WorkflowResult<>).Assembly
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain("Application", references);
        Assert.DoesNotContain("Infrastructure", references);
        Assert.DoesNotContain("AppApi", references);
    }
}
