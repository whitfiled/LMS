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

using System.Text.Json;
using Domain.Content;
using Domain.Outcomes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence.Configuration;

internal static class OutcomeConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureContentTag(modelBuilder.Entity<ContentTag>());
        ConfigureOutcome(modelBuilder.Entity<LearningOutcome>());
        ConfigureOutcomeGroup(modelBuilder.Entity<LearningOutcomeGroup>());
        ConfigureOutcomeResult(modelBuilder.Entity<LearningOutcomeResult>());
        ConfigureQuestionResult(modelBuilder.Entity<LearningOutcomeQuestionResult>());
    }

    private static void ConfigureContentTag(EntityTypeBuilder<ContentTag> entity)
    {
        entity.ToTable("ContentTags");
        entity.HasKey(tag => tag.Id);
        entity.Property(tag => tag.Id).ValueGeneratedOnAdd();
        entity.Property(tag => tag.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(tag => tag.ContentType).HasMaxLength(128);
        entity.Property(tag => tag.AssociatedAssetType).HasMaxLength(128);
        entity.Property(tag => tag.Title).HasMaxLength(255);
        entity.Property(tag => tag.Tag).HasMaxLength(255);
        entity.Property(tag => tag.Url).HasMaxLength(2048);
        entity.Property(tag => tag.TagType).HasMaxLength(64).IsRequired();
        entity.Property(tag => tag.ContextCode).HasMaxLength(255);
        entity.Property(tag => tag.MigrationId).HasMaxLength(255);
        entity.Property(tag => tag.Comments).HasColumnType("nvarchar(max)");
        entity.Property(tag => tag.WorkflowState).HasConversion<int>();

        entity.HasOne(tag => tag.RootAccount)
            .WithMany()
            .HasForeignKey(tag => tag.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(tag => tag.LearningOutcome)
            .WithMany(outcome => outcome.Alignments)
            .HasForeignKey(tag => tag.LearningOutcomeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(tag => new { tag.ContextType, tag.ContextId });
        entity.HasIndex(tag => new { tag.AssociatedAssetType, tag.AssociatedAssetId });
    }

    private static void ConfigureOutcome(EntityTypeBuilder<LearningOutcome> entity)
    {
        entity.ToTable("LearningOutcomes");
        entity.HasKey(outcome => outcome.Id);
        entity.Property(outcome => outcome.Id).ValueGeneratedOnAdd();
        entity.Property(outcome => outcome.ContextType).HasMaxLength(64);
        entity.Property(outcome => outcome.ContextCode).HasMaxLength(255);
        entity.Property(outcome => outcome.ShortDescription).HasMaxLength(255).IsRequired();
        entity.Property(outcome => outcome.DisplayName).HasMaxLength(255);
        entity.Property(outcome => outcome.VendorGuid).HasMaxLength(255);
        entity.Property(outcome => outcome.MigrationId).HasMaxLength(255);
        entity.Property(outcome => outcome.CalculationMethod).HasMaxLength(64);
        entity.Property(outcome => outcome.Data).HasColumnType("nvarchar(max)");
        entity.Property(outcome => outcome.RootAccountIds)
            .HasConversion(new ValueConverter<long[]?, string?>(
                values => values == null ? null : JsonSerializer.Serialize(values, (JsonSerializerOptions?)null),
                json => json == null ? null : JsonSerializer.Deserialize<long[]>(json, (JsonSerializerOptions?)null)))
            .HasColumnType("nvarchar(max)");
        entity.Property(outcome => outcome.WorkflowState).HasConversion<int>();

        entity.HasOne(outcome => outcome.CopiedFromOutcome)
            .WithMany(outcome => outcome.ClonedOutcomes)
            .HasForeignKey(outcome => outcome.CopiedFromOutcomeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(outcome => outcome.ContextAccount);
        entity.Ignore(outcome => outcome.ContextCourse);
        entity.HasIndex(outcome => new { outcome.ContextType, outcome.ContextId });
    }

    private static void ConfigureOutcomeGroup(EntityTypeBuilder<LearningOutcomeGroup> entity)
    {
        entity.ToTable("LearningOutcomeGroups");
        entity.HasKey(group => group.Id);
        entity.Property(group => group.Id).ValueGeneratedOnAdd();
        entity.Property(group => group.ContextType).HasMaxLength(64);
        entity.Property(group => group.Title).HasMaxLength(255).IsRequired();
        entity.Property(group => group.VendorGuid).HasMaxLength(255);
        entity.Property(group => group.MigrationId).HasMaxLength(255);
        entity.Property(group => group.WorkflowState).HasConversion<int>();

        entity.HasOne(group => group.ParentOutcomeGroup)
            .WithMany(group => group.ChildOutcomeGroups)
            .HasForeignKey(group => group.LearningOutcomeGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.RootOutcomeGroup)
            .WithMany()
            .HasForeignKey(group => group.RootLearningOutcomeGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.SourceOutcomeGroup)
            .WithMany(group => group.DestinationOutcomeGroups)
            .HasForeignKey(group => group.SourceOutcomeGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(group => group.ContextAccount);
        entity.Ignore(group => group.ContextCourse);
        entity.Ignore(group => group.ChildOutcomeLinks);
        entity.HasIndex(group => new { group.ContextType, group.ContextId });
    }

    private static void ConfigureOutcomeResult(EntityTypeBuilder<LearningOutcomeResult> entity)
    {
        entity.ToTable("LearningOutcomeResults");
        entity.HasKey(result => result.Id);
        entity.Property(result => result.Id).ValueGeneratedOnAdd();
        entity.Property(result => result.ContextType).HasMaxLength(64);
        entity.Property(result => result.AssociationType).HasMaxLength(128);
        entity.Property(result => result.ArtifactType).HasMaxLength(128);
        entity.Property(result => result.AssociatedAssetType).HasMaxLength(128);
        entity.Property(result => result.Title).HasMaxLength(255);
        entity.Property(result => result.UserUuid).HasMaxLength(255);
        entity.Property(result => result.WorkflowState).HasConversion<int>();

        entity.HasOne(result => result.User)
            .WithMany()
            .HasForeignKey(result => result.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(result => result.LearningOutcome)
            .WithMany(outcome => outcome.LearningOutcomeResults)
            .HasForeignKey(result => result.LearningOutcomeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(result => result.Alignment)
            .WithMany(tag => tag.LearningOutcomeResults)
            .HasForeignKey(result => result.ContentTagId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(result => result.RootAccount)
            .WithMany()
            .HasForeignKey(result => result.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(result => new { result.LearningOutcomeId, result.UserId });
    }

    private static void ConfigureQuestionResult(EntityTypeBuilder<LearningOutcomeQuestionResult> entity)
    {
        entity.ToTable("LearningOutcomeQuestionResults");
        entity.HasKey(result => result.Id);
        entity.Property(result => result.Id).ValueGeneratedOnAdd();
        entity.Property(result => result.AssociatedAssetType).HasMaxLength(128);
        entity.Property(result => result.Title).HasMaxLength(255);

        entity.HasOne(result => result.LearningOutcomeResult)
            .WithMany(outcome => outcome.LearningOutcomeQuestionResults)
            .HasForeignKey(result => result.LearningOutcomeResultId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(result => result.LearningOutcome)
            .WithMany()
            .HasForeignKey(result => result.LearningOutcomeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(result => result.RootAccount)
            .WithMany()
            .HasForeignKey(result => result.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
