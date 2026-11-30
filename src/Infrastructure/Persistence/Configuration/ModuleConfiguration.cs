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
        ConfigureModule(modelBuilder, modelBuilder.Entity<ContextModule>());
        ConfigureProgression(modelBuilder.Entity<ContextModuleProgression>());
    }

    private static void ConfigureModule(ModelBuilder modelBuilder, EntityTypeBuilder<ContextModule> entity)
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

        entity.Ignore(module => module.ContextModuleProgressions);

        entity.HasMany(module => module.Items)
            .WithOne(item => item.ContextModule)
            .HasForeignKey(item => item.ContextModuleId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.OwnsMany(module => module.Prerequisites, prerequisite =>
        {
            prerequisite.ToTable("ContextModulePrerequisites");
            prerequisite.WithOwner().HasForeignKey("ContextModuleId");
            prerequisite.HasKey("ContextModuleId", nameof(ModulePrerequisite.Id));
            prerequisite.Property(item => item.Id).ValueGeneratedOnAdd();
            prerequisite.Property(item => item.Type).HasMaxLength(64).IsRequired();
            prerequisite.Property(item => item.Name).HasMaxLength(255).IsRequired();
            prerequisite.HasIndex(nameof(ModulePrerequisite.PrerequisiteModuleId));
        });

        entity.OwnsMany(module => module.CompletionRequirements, requirement =>
        {
            requirement.ToTable("ContextModuleCompletionRequirements");
            requirement.WithOwner().HasForeignKey("ContextModuleId");
            requirement.HasKey("ContextModuleId", nameof(ModuleCompletionRequirement.Id));
            requirement.Property(item => item.Id).ValueGeneratedNever();
            requirement.Property(item => item.Type).HasMaxLength(64).IsRequired();
            requirement.Property(item => item.MinScore).HasColumnType("float");
            requirement.Property(item => item.MinPercentage).HasColumnType("float");
        });

        var moduleItem = modelBuilder.Entity<ModuleItem>();
        moduleItem.ToTable("ContextModuleItems");
        moduleItem.HasKey(item => item.Id);
        moduleItem.Property(item => item.Id).ValueGeneratedOnAdd();
        moduleItem.Property(item => item.ContentType).HasMaxLength(128).IsRequired();
        moduleItem.Property(item => item.Title).HasMaxLength(255);
        moduleItem.HasIndex(item => new { item.ContextModuleId, item.Position });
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
