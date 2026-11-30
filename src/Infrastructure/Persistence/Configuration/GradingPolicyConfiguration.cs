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

using Domain.Grading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class GradingPolicyConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureGradingStandard(modelBuilder.Entity<GradingStandard>());
        ConfigurePostPolicy(modelBuilder.Entity<PostPolicy>());
        ConfigureLatePolicy(modelBuilder.Entity<LatePolicy>());
    }

    private static void ConfigureGradingStandard(EntityTypeBuilder<GradingStandard> entity)
    {
        entity.ToTable("GradingStandards");
        entity.HasKey(standard => standard.Id);
        entity.Property(standard => standard.Id).ValueGeneratedOnAdd();
        entity.Property(standard => standard.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(standard => standard.Title).HasMaxLength(255);
        entity.Property(standard => standard.ContextCode).HasMaxLength(255);
        entity.Property(standard => standard.MigrationId).HasMaxLength(255);
        entity.Property(standard => standard.Data).HasColumnType("nvarchar(max)");
        entity.Property(standard => standard.ScalingFactor).HasPrecision(5, 2);
        entity.Property(standard => standard.WorkflowState).HasConversion<int>();

        entity.HasOne(standard => standard.User)
            .WithMany()
            .HasForeignKey(standard => standard.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ContextAccount and ContextCourse share the polymorphic ContextId and
        // ContextType pair. They remain scalar ownership metadata until a
        // provider-safe polymorphic mapping is designed.
        entity.Ignore(standard => standard.ContextAccount);
        entity.Ignore(standard => standard.ContextCourse);
        entity.Ignore(standard => standard.Assignments);
        entity.Ignore(standard => standard.Courses);
        entity.Ignore(standard => standard.Accounts);
        entity.HasIndex(standard => new { standard.ContextType, standard.ContextId });
    }

    private static void ConfigurePostPolicy(EntityTypeBuilder<PostPolicy> entity)
    {
        entity.ToTable("PostPolicies");
        entity.HasKey(policy => policy.Id);
        entity.Property(policy => policy.Id).ValueGeneratedOnAdd();

        entity.HasOne(policy => policy.Course)
            .WithMany(course => course.PostPolicies)
            .HasForeignKey(policy => policy.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(policy => policy.Assignment)
            .WithOne(assignment => assignment.PostPolicy)
            .HasForeignKey<PostPolicy>(policy => policy.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(policy => new { policy.CourseId, policy.AssignmentId });
    }

    private static void ConfigureLatePolicy(EntityTypeBuilder<LatePolicy> entity)
    {
        entity.ToTable("LatePolicies");
        entity.HasKey(policy => policy.Id);
        entity.Property(policy => policy.Id).ValueGeneratedOnAdd();
        entity.Property(policy => policy.LateSubmissionInterval).HasMaxLength(16).IsRequired();
        entity.Property(policy => policy.MissingSubmissionDeduction).HasPrecision(5, 2);
        entity.Property(policy => policy.LateSubmissionDeduction).HasPrecision(5, 2);
        entity.Property(policy => policy.LateSubmissionMinimumPercent).HasPrecision(5, 2);

        entity.HasOne(policy => policy.Course)
            .WithOne(course => course.LatePolicy)
            .HasForeignKey<LatePolicy>(policy => policy.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(policy => policy.CourseId).IsUnique();
    }
}
