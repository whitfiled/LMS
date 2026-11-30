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

using Domain.Modules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class ModuleConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureModule(modelBuilder.Entity<ContextModule>());
        ConfigureProgression(modelBuilder.Entity<ContextModuleProgression>());
    }

    private static void ConfigureModule(EntityTypeBuilder<ContextModule> entity)
    {
        entity.ToTable("ContextModules");
        entity.HasKey(module => module.Id);
        entity.Property(module => module.Id).ValueGeneratedOnAdd();
        entity.Property(module => module.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(module => module.Name).HasMaxLength(255);
        entity.Property(module => module.MigrationId).HasMaxLength(255);
        entity.Property(module => module.CompletionEvents).HasColumnType("nvarchar(max)");
        entity.Property(module => module.WorkflowState).HasConversion<int>();

        entity.HasOne(module => module.RootAccount)
            .WithMany()
            .HasForeignKey(module => module.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(module => module.ContentTags)
            .WithOne(tag => tag.ContextModule)
            .HasForeignKey(tag => tag.ContextModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Requirements, prerequisites, items, and evaluator payloads are not
        // independent entities in the current Domain model.
        entity.Ignore(module => module.Prerequisites);
        entity.Ignore(module => module.CompletionRequirements);
        entity.Ignore(module => module.ContextModuleProgressions);
        entity.Ignore(module => module.Items);
        entity.HasIndex(module => new { module.ContextType, module.ContextId });
    }

    private static void ConfigureProgression(EntityTypeBuilder<ContextModuleProgression> entity)
    {
        entity.ToTable("ContextModuleProgressions");
        entity.HasKey(progression => progression.Id);
        entity.Property(progression => progression.Id).ValueGeneratedOnAdd();
        entity.Property(progression => progression.WorkflowState).HasConversion<int>();

        entity.HasOne(progression => progression.ContextModule)
            .WithMany(module => module.ContextModuleProgressions)
            .HasForeignKey(progression => progression.ContextModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(progression => progression.User)
            .WithMany(user => user.ContextModuleProgressions)
            .HasForeignKey(progression => progression.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(progression => progression.RootAccount)
            .WithMany()
            .HasForeignKey(progression => progression.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(progression => progression.RequirementsMet);
        entity.Ignore(progression => progression.IncompleteRequirements);
        entity.HasIndex(progression => new { progression.ContextModuleId, progression.UserId }).IsUnique();
    }
}
