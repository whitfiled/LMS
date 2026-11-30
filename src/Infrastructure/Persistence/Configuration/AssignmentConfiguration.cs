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

using Domain.Assignments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class AssignmentConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureAssignmentGroup(modelBuilder.Entity<AssignmentGroup>());
        ConfigureAssignment(modelBuilder);
    }

    private static void ConfigureAssignmentGroup(EntityTypeBuilder<AssignmentGroup> entity)
    {
        entity.ToTable("AssignmentGroups");
        entity.HasKey(group => group.Id);
        entity.Property(group => group.Id).ValueGeneratedOnAdd();
        entity.Property(group => group.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(group => group.Name).HasMaxLength(255);
        entity.Property(group => group.DefaultAssignmentName).HasMaxLength(255);
        entity.Property(group => group.AssignmentWeightingScheme).HasMaxLength(64);
        entity.Property(group => group.ContextCode).HasMaxLength(255);
        entity.Property(group => group.MigrationId).HasMaxLength(255);
        entity.Property(group => group.SisSourceId).HasMaxLength(255);
        entity.Property(group => group.WorkflowState).HasConversion<int>();

        entity.HasOne(group => group.RootAccount)
            .WithMany()
            .HasForeignKey(group => group.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(group => new { group.ContextType, group.ContextId });
    }

    private static void ConfigureAssignment(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AbstractAssignment>();

        entity.ToTable("Assignments");
        entity.HasKey(assignment => assignment.Id);
        entity.Property(assignment => assignment.Id).ValueGeneratedOnAdd();
        entity.Property(assignment => assignment.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(assignment => assignment.Title).HasMaxLength(255);
        entity.Property(assignment => assignment.GradingType).HasMaxLength(64).IsRequired();
        entity.Property(assignment => assignment.SubmissionTypes).HasMaxLength(255).IsRequired();
        entity.Property(assignment => assignment.TimeZoneEdited).HasMaxLength(128);
        entity.Property(assignment => assignment.SisSourceId).HasMaxLength(255);
        entity.Property(assignment => assignment.IntegrationId).HasMaxLength(255);
        entity.Property(assignment => assignment.MigrationId).HasMaxLength(255);
        entity.Property(assignment => assignment.WorkflowState).HasConversion<int>();

        entity.HasOne(assignment => assignment.RootAccount)
            .WithMany()
            .HasForeignKey(assignment => assignment.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(assignment => assignment.AllowedExtensions);

        var assignmentEntity = modelBuilder.Entity<Assignment>();
        assignmentEntity.HasBaseType<AbstractAssignment>();
        assignmentEntity.HasOne(assignment => assignment.AssignmentGroup)
            .WithMany(group => group.Assignments)
            .HasForeignKey(assignment => assignment.AssignmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(assignment => new { assignment.ContextType, assignment.ContextId });
    }
}
