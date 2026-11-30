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

using System.Text.Json.Nodes;
using Domain.Grading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class GradingPeriodConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureGroup(modelBuilder.Entity<GradingPeriodGroup>());
        ConfigurePeriod(modelBuilder.Entity<GradingPeriod>());
        ConfigureScore(modelBuilder.Entity<Score>());
        ConfigureScoreMetadata(modelBuilder.Entity<ScoreMetadata>());
    }

    private static void ConfigureGroup(EntityTypeBuilder<GradingPeriodGroup> entity)
    {
        entity.ToTable("GradingPeriodGroups");
        entity.HasKey(group => group.Id);
        entity.Property(group => group.Id).ValueGeneratedOnAdd();
        entity.Property(group => group.Title).HasMaxLength(255);
        entity.Property(group => group.WorkflowState).HasConversion<int>();

        // Canvas maps this navigation through AccountId. RootAccountId is
        // separate denormalized metadata and is not used as this FK.
        entity.HasOne(group => group.RootAccount)
            .WithMany(account => account.GradingPeriodGroups)
            .HasForeignKey(group => group.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.Course)
            .WithMany(course => course.GradingPeriodGroups)
            .HasForeignKey(group => group.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(group => group.EnrollmentTerms)
            .WithOne(term => term.GradingPeriodGroup)
            .HasForeignKey(term => term.GradingPeriodGroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePeriod(EntityTypeBuilder<GradingPeriod> entity)
    {
        entity.ToTable("GradingPeriods");
        entity.HasKey(period => period.Id);
        entity.Property(period => period.Id).ValueGeneratedOnAdd();
        entity.Property(period => period.Title).HasMaxLength(255);
        entity.Property(period => period.Weight).HasColumnType("float");
        entity.Property(period => period.WorkflowState).HasConversion<int>();

        entity.HasOne(period => period.GradingPeriodGroup)
            .WithMany(group => group.GradingPeriods)
            .HasForeignKey(period => period.GradingPeriodGroupId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    private static void ConfigureScore(EntityTypeBuilder<Score> entity)
    {
        entity.ToTable("Scores");
        entity.HasKey(score => score.Id);
        entity.Property(score => score.Id).ValueGeneratedOnAdd();
        entity.Property(score => score.WorkflowState).HasConversion<int>();

        entity.HasOne(score => score.Enrollment)
            .WithMany(enrollment => enrollment.Scores)
            .HasForeignKey(score => score.EnrollmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(score => score.GradingPeriod)
            .WithMany(period => period.Scores)
            .HasForeignKey(score => score.GradingPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(score => score.AssignmentGroup)
            .WithMany(group => group.Scores)
            .HasForeignKey(score => score.AssignmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(score => score.RootAccount)
            .WithMany()
            .HasForeignKey(score => score.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(score => new { score.EnrollmentId, score.GradingPeriodId, score.AssignmentGroupId });
    }

    private static void ConfigureScoreMetadata(EntityTypeBuilder<ScoreMetadata> entity)
    {
        entity.ToTable("ScoreMetadata");
        entity.HasKey(metadata => metadata.Id);
        entity.Property(metadata => metadata.Id).ValueGeneratedOnAdd();
        entity.Property(metadata => metadata.CalculationDetails)
            .HasConversion(
                details => details.ToJsonString(),
                json => JsonNode.Parse(json)!.AsObject())
            .HasColumnType("nvarchar(max)")
            .IsRequired();
        entity.Property(metadata => metadata.WorkflowState).HasConversion<int>();

        entity.HasOne(metadata => metadata.Score)
            .WithOne(score => score.ScoreMetadata)
            .HasForeignKey<ScoreMetadata>(metadata => metadata.ScoreId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(metadata => metadata.ScoreId).IsUnique();
    }
}
