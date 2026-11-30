/*
 * PRIVATE AND PROPRIETARY SOFTWARE
 * Copyright (c) 2027 James Grant Whitfiled. All rights reserved.
 *
 * This software and its associated source code, documentation, and other
 * materials are private and proprietary property of the copyright holder.
 * No permission or license is granted to use, copy, modify, publish,
 * distribute, sublicense, sell, or create derivative works without prior
 * written permission.
 */

using Infrastructure.Persistence;
using Domain.Modules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace Infrastructure.Tests.Persistence;

public sealed class LmsDbContextModelTests
{
    [Fact]
    public void SqlServer_model_contains_the_explicitly_mapped_entities()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LmsModelCheck;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        using var context = new LmsDbContext(options);
        var entityNames = context.Model.GetEntityTypes().Select(entity => entity.ClrType.Name).ToHashSet();

        Assert.Contains("Account", entityNames);
        Assert.Contains("Course", entityNames);
        Assert.Contains("Assignment", entityNames);
        Assert.Contains("Submission", entityNames);
        Assert.Contains("QuizSubmission", entityNames);
        Assert.Contains("Rubric", entityNames);
        Assert.Contains("ContextModule", entityNames);
        Assert.Contains("Wiki", entityNames);
    }

    [Fact]
    public void Module_evidence_records_are_persisted_but_domain_helpers_are_not_entities()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LmsModelCheck;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        using var context = new LmsDbContext(options);
        var entityNames = context.Model.GetEntityTypes().Select(entity => entity.ClrType.Name).ToHashSet();

        Assert.Contains("ModuleItem", entityNames);
        Assert.Contains("ModuleCompletionRequirement", entityNames);
        Assert.Contains("ModulePrerequisite", entityNames);
        Assert.DoesNotContain("GradeVisibilityResult", entityNames);
        Assert.DoesNotContain("DomainValidationResult", entityNames);
    }

    [Fact]
    public void Module_requirement_id_is_supplied_by_the_caller()
    {
        var options = new DbContextOptionsBuilder<LmsDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LmsModelCheck;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        using var context = new LmsDbContext(options);
        var requirement = context.Model.FindEntityType(typeof(ModuleCompletionRequirement));

        Assert.NotNull(requirement);
        Assert.Equal(ValueGenerated.Never, requirement.FindProperty(nameof(ModuleCompletionRequirement.Id))!.ValueGenerated);
    }
}
