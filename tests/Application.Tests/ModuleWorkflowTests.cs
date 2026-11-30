/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 */

using Application.Workflows;
using Contracts.Workflows;
using Domain.Modules;
using Xunit;

namespace Application.Tests;

public sealed class ModuleWorkflowTests
{
    private static readonly DateTimeOffset Now = new(2026, 2, 1, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Publishes_module_and_saves_once()
    {
        var module = CreateModule();
        Assert.True(module.TryUnpublish(out _));
        var persistence = new TestPersistence();
        var workflow = new PublishModuleWorkflow(new TestModuleWorkflowRepository(module), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishModuleRequest(12), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(ContextModuleWorkflowState.Active, module.WorkflowState);
        Assert.Equal(Now, module.UpdatedAt);
        Assert.Equal(1, persistence.SaveCount);
    }

    [Fact]
    public async Task Rejects_invalid_publication_without_mutating_or_saving()
    {
        var module = CreateModule();
        Assert.True(module.TryUnpublish(out _));
        module.Name = null;
        var before = (module.WorkflowState, module.UpdatedAt);
        var persistence = new TestPersistence();
        var workflow = new PublishModuleWorkflow(new TestModuleWorkflowRepository(module), persistence, new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new PublishModuleRequest(12), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.DomainRejected, result.FailureKind);
        Assert.Equal(before, (module.WorkflowState, module.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Denied_unpublication_does_not_mutate_or_save()
    {
        var module = CreateModule();
        var before = (module.WorkflowState, module.UpdatedAt);
        var persistence = new TestPersistence();
        var authorization = new TestAuthorization { AllowUnpublishModule = false };
        var workflow = new UnpublishModuleWorkflow(new TestModuleWorkflowRepository(module), persistence, new TestCurrentUser(7), authorization, new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new UnpublishModuleRequest(12), CancellationToken.None);

        Assert.Equal(WorkflowFailureKind.Forbidden, result.FailureKind);
        Assert.Equal(before, (module.WorkflowState, module.UpdatedAt));
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Evaluates_evidence_without_persisting_progression()
    {
        var module = CreateModule();
        module.Items.Add(new ModuleItem(21, "Assignment", 1) { CompletionRequired = true });
        module.CompletionRequirements.Add(new ModuleCompletionRequirement(21, "must_complete"));
        var persistence = new TestPersistence();
        var workflow = new EvaluateModuleWorkflow(new TestModuleWorkflowRepository(module), new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new EvaluateModuleRequest(12, [], [new(21, true)]), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value!.IsUnlocked);
        Assert.True(result.Value.IsComplete);
        Assert.Equal(0, persistence.SaveCount);
    }

    [Fact]
    public async Task Rejects_invalid_evidence_without_persisting()
    {
        var module = CreateModule();
        module.Items.Add(new ModuleItem(21, "Assignment", 1) { CompletionRequired = true });
        var persistence = new TestPersistence();
        var workflow = new EvaluateModuleWorkflow(new TestModuleWorkflowRepository(module), new TestCurrentUser(7), new TestAuthorization(), new FixedTimeProvider(Now));

        var result = await workflow.ExecuteAsync(new EvaluateModuleRequest(12, [], [new(999, true)]), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value!.Errors, error => error.Contains("evidence", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, persistence.SaveCount);
    }

    private static ContextModule CreateModule() => new(12)
    {
        ContextId = 9,
        ContextType = "Course",
        Name = "Week 1",
        CreatedAt = Now.AddDays(-1),
        UpdatedAt = Now.AddDays(-1)
    };
}
