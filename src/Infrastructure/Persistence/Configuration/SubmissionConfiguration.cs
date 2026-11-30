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
using Domain.Submissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class SubmissionConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureSubmission(modelBuilder.Entity<Submission>());
        ConfigureCustomGradeStatus(modelBuilder.Entity<CustomGradeStatus>());
    }

    private static void ConfigureSubmission(EntityTypeBuilder<Submission> entity)
    {
        entity.ToTable("Submissions");
        entity.HasKey(submission => submission.Id);
        entity.Property(submission => submission.Id).ValueGeneratedOnAdd();
        entity.Property(submission => submission.SubmissionType).HasMaxLength(64);
        entity.Property(submission => submission.Url).HasMaxLength(2048);
        entity.Property(submission => submission.Grade).HasMaxLength(64);
        entity.Property(submission => submission.PublishedGrade).HasMaxLength(64);
        entity.Property(submission => submission.LatePolicyStatus).HasMaxLength(64);
        entity.Property(submission => submission.AttachmentIds).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.Body).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.Feedback).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.PublishedFeedback).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.WorkflowState).HasConversion<int>();
        entity.Property(submission => submission.PointsDeducted).HasPrecision(18, 2);

        entity.HasOne(submission => submission.Assignment)
            .WithMany(assignment => assignment.Submissions)
            .HasForeignKey(submission => submission.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.User)
            .WithMany(user => user.Submissions)
            .HasForeignKey(submission => submission.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.Course)
            .WithMany(course => course.Submissions)
            .HasForeignKey(submission => submission.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.RootAccount)
            .WithMany()
            .HasForeignKey(submission => submission.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.Group)
            .WithMany()
            .HasForeignKey(submission => submission.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.Attachment)
            .WithMany()
            .HasForeignKey(submission => submission.AttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.GradingPeriod)
            .WithMany(period => period.Submissions)
            .HasForeignKey(submission => submission.GradingPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        // This stored reference is separate from QuizSubmission.SubmissionId.
        entity.HasOne(submission => submission.QuizSubmission)
            .WithMany()
            .HasForeignKey(submission => submission.QuizSubmissionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(submission => new { submission.AssignmentId, submission.UserId });
    }

    private static void ConfigureCustomGradeStatus(EntityTypeBuilder<CustomGradeStatus> entity)
    {
        entity.ToTable("CustomGradeStatuses");
        entity.HasKey(status => status.Id);
        entity.Property(status => status.Id).ValueGeneratedOnAdd();
        entity.Property(status => status.Name).HasMaxLength(255).IsRequired();
        entity.Property(status => status.Color).HasMaxLength(64).IsRequired();
        entity.Property(status => status.Icon).HasMaxLength(255);
        entity.Property(status => status.WorkflowState).HasConversion<int>();

        entity.HasOne(status => status.RootAccount)
            .WithMany(account => account.CustomGradeStatuses)
            .HasForeignKey(status => status.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(status => status.CreatedBy)
            .WithMany()
            .HasForeignKey(status => status.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(status => status.DeletedBy)
            .WithMany()
            .HasForeignKey(status => status.DeletedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(status => status.Submissions)
            .WithOne(submission => submission.CustomGradeStatus)
            .HasForeignKey(submission => submission.CustomGradeStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(status => status.Scores)
            .WithOne(score => score.CustomGradeStatus)
            .HasForeignKey(score => score.CustomGradeStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
