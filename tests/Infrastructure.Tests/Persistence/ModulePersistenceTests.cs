/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2027 James Grant Whitfiled. All rights reserved. */

using Domain.Modules;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class ModulePersistenceTests
{
    [Fact]
    public async Task Requirement_keeps_the_item_id_and_evaluates_after_database_reload()
    {
        var connectionString = Environment.GetEnvironmentVariable("LMS_SQLSERVER_CONNECTION") ??
            "Server=(localdb)\\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;";
        var options = new DbContextOptionsBuilder<LmsDbContext>().UseSqlServer(connectionString).Options;

        await using var context = new LmsDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync();
        var module = new ContextModule { ContextId = 1, ContextType = "Course", Name = "Persistence test" };
        var item = new ModuleItem { ContentType = "Assignment", Position = 1, CompletionRequired = true };
        module.Items.Add(item);
        context.ContextModules.Add(module);
        await context.SaveChangesAsync();

        module.CompletionRequirements.Add(new ModuleCompletionRequirement(item.Id, "min_score") { MinScore = 80 });
        await context.SaveChangesAsync();
        var moduleId = module.Id;
        var itemId = item.Id;
        context.ChangeTracker.Clear();

        var loaded = await new ModuleWorkflowRepository(context).FindForLifecycleAsync(moduleId, CancellationToken.None);

        Assert.NotNull(loaded);
        Assert.Equal(itemId, Assert.Single(loaded.CompletionRequirements).Id);
        Assert.Equal(itemId, Assert.Single(loaded.Items).Id);
        var result = ModuleBehavior.Evaluate(loaded, [], [new ModuleItemEvidence(itemId, true, 90)], DateTimeOffset.UtcNow);
        Assert.Empty(result.Errors);
        Assert.True(result.IsComplete);

        await transaction.RollbackAsync();
    }
}
