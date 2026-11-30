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

using Domain.Rubrics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class RubricConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureRubric(modelBuilder.Entity<Rubric>());
        ConfigureAssociation(modelBuilder.Entity<RubricAssociation>());
        ConfigureAssessment(modelBuilder.Entity<RubricAssessment>());
        ConfigureCriterion(modelBuilder.Entity<RubricCriterion>());
    }

    private static void ConfigureRubric(EntityTypeBuilder<Rubric> entity)
    {
        entity.ToTable("Rubrics");
        entity.HasKey(rubric => rubric.Id);
        entity.Property(rubric => rubric.Id).ValueGeneratedOnAdd();
        entity.Property(rubric => rubric.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(rubric => rubric.Title).HasMaxLength(255);
        entity.Property(rubric => rubric.ContextCode).HasMaxLength(255);
        entity.Property(rubric => rubric.MigrationId).HasMaxLength(255);
        entity.Property(rubric => rubric.Data).HasColumnType("nvarchar(max)");
        entity.Property(rubric => rubric.PointsPossible).HasColumnType("float");
        entity.Property(rubric => rubric.RatingOrder).HasMaxLength(32).IsRequired();
        entity.Property(rubric => rubric.ButtonDisplay).HasMaxLength(32).IsRequired();
        entity.Property(rubric => rubric.WorkflowState).HasConversion<int>();

        entity.HasOne(rubric => rubric.RootAccount)
            .WithMany()
            .HasForeignKey(rubric => rubric.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(rubric => rubric.User)
            .WithMany()
            .HasForeignKey(rubric => rubric.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(rubric => rubric.SourceRubric)
            .WithMany()
            .HasForeignKey(rubric => rubric.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(rubric => rubric.RubricAssociations)
            .WithOne(association => association.Rubric)
            .HasForeignKey(association => association.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(rubric => rubric.RubricCriteria)
            .WithOne(criterion => criterion.Rubric)
            .HasForeignKey(criterion => criterion.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(rubric => new { rubric.ContextType, rubric.ContextId });
    }

    private static void ConfigureAssociation(EntityTypeBuilder<RubricAssociation> entity)
    {
        entity.ToTable("RubricAssociations");
        entity.HasKey(association => association.Id);
        entity.Property(association => association.Id).ValueGeneratedOnAdd();
        entity.Property(association => association.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(association => association.AssociationType).HasMaxLength(128).IsRequired();
        entity.Property(association => association.Title).HasMaxLength(255);
        entity.Property(association => association.ContextCode).HasMaxLength(255);
        entity.Property(association => association.Url).HasMaxLength(2048);
        entity.Property(association => association.SummaryData).HasColumnType("nvarchar(max)");
        entity.Property(association => association.Purpose).HasMaxLength(64).IsRequired();
        entity.Property(association => association.WorkflowState).HasConversion<int>();

        entity.HasOne(association => association.Rubric)
            .WithMany(rubric => rubric.RubricAssociations)
            .HasForeignKey(association => association.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(association => association.RootAccount)
            .WithMany()
            .HasForeignKey(association => association.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(association => association.RubricAssessments)
            .WithOne(assessment => assessment.RubricAssociation)
            .HasForeignKey(assessment => assessment.RubricAssociationId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(association => new { association.ContextType, association.ContextId });
        entity.HasIndex(association => new { association.AssociationType, association.AssociationId });
    }

    private static void ConfigureAssessment(EntityTypeBuilder<RubricAssessment> entity)
    {
        entity.ToTable("RubricAssessments");
        entity.HasKey(assessment => assessment.Id);
        entity.Property(assessment => assessment.Id).ValueGeneratedOnAdd();
        entity.Property(assessment => assessment.ArtifactType).HasMaxLength(128).IsRequired();
        entity.Property(assessment => assessment.AssessmentType).HasMaxLength(64).IsRequired();
        entity.Property(assessment => assessment.Data).HasColumnType("nvarchar(max)");
        entity.Property(assessment => assessment.Score).HasColumnType("float");

        entity.HasOne(assessment => assessment.Rubric)
            .WithMany()
            .HasForeignKey(assessment => assessment.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(assessment => assessment.RubricAssociation)
            .WithMany(association => association.RubricAssessments)
            .HasForeignKey(assessment => assessment.RubricAssociationId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(assessment => assessment.User)
            .WithMany()
            .HasForeignKey(assessment => assessment.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(assessment => assessment.Assessor)
            .WithMany()
            .HasForeignKey(assessment => assessment.AssessorId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(assessment => assessment.RootAccount)
            .WithMany()
            .HasForeignKey(assessment => assessment.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(assessment => new { assessment.ArtifactType, assessment.ArtifactId });
    }

    private static void ConfigureCriterion(EntityTypeBuilder<RubricCriterion> entity)
    {
        entity.ToTable("RubricCriteria");
        entity.HasKey(criterion => criterion.Id);
        entity.Property(criterion => criterion.Id).ValueGeneratedOnAdd();
        entity.Property(criterion => criterion.Points).HasPrecision(18, 2);
        entity.Property(criterion => criterion.MasteryPoints).HasPrecision(18, 2);
        entity.Property(criterion => criterion.Description).HasMaxLength(1024);
        entity.Property(criterion => criterion.LongDescription).HasColumnType("nvarchar(max)");
        entity.Property(criterion => criterion.WorkflowState).HasConversion<int>();

        entity.HasOne(criterion => criterion.Rubric)
            .WithMany(rubric => rubric.RubricCriteria)
            .HasForeignKey(criterion => criterion.RubricId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(criterion => criterion.CreatedBy)
            .WithMany()
            .HasForeignKey(criterion => criterion.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(criterion => criterion.DeletedBy)
            .WithMany()
            .HasForeignKey(criterion => criterion.DeletedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(criterion => new { criterion.RubricId, criterion.Order });
    }
}
