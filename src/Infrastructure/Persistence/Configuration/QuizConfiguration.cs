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

using Domain.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class QuizConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureQuiz(modelBuilder.Entity<Quiz>());
        ConfigureQuizGroup(modelBuilder.Entity<QuizGroup>());
        ConfigureQuizQuestion(modelBuilder.Entity<QuizQuestion>());
        ConfigureQuizSubmission(modelBuilder.Entity<QuizSubmission>());
        ConfigureQuizSubmissionEvent(modelBuilder.Entity<QuizSubmissionEvent>());
    }

    private static void ConfigureQuiz(EntityTypeBuilder<Quiz> entity)
    {
        entity.ToTable("Quizzes");
        entity.HasKey(quiz => quiz.Id);
        entity.Property(quiz => quiz.Id).ValueGeneratedOnAdd();
        entity.Property(quiz => quiz.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(quiz => quiz.Title).HasMaxLength(255);
        entity.Property(quiz => quiz.QuizData).HasColumnType("nvarchar(max)");
        entity.Property(quiz => quiz.QuizType).HasMaxLength(64);
        entity.Property(quiz => quiz.ScoringPolicy).HasMaxLength(64);
        entity.Property(quiz => quiz.HideResults).HasMaxLength(64);
        entity.Property(quiz => quiz.AccessCode).HasMaxLength(255);
        entity.Property(quiz => quiz.IpFilter).HasMaxLength(255);
        entity.Property(quiz => quiz.MigrationId).HasMaxLength(255);
        entity.Property(quiz => quiz.WorkflowState).HasConversion<int>();
        entity.Property(quiz => quiz.PointsPossible).HasColumnType("float");

        entity.HasOne(quiz => quiz.RootAccount)
            .WithMany()
            .HasForeignKey(quiz => quiz.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(quiz => quiz.Assignment)
            .WithOne(assignment => assignment.Quiz)
            .HasForeignKey<Quiz>(quiz => quiz.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(quiz => quiz.AssignmentGroup)
            .WithMany()
            .HasForeignKey(quiz => quiz.AssignmentGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(quiz => new { quiz.ContextType, quiz.ContextId });
    }

    private static void ConfigureQuizGroup(EntityTypeBuilder<QuizGroup> entity)
    {
        entity.ToTable("QuizGroups");
        entity.HasKey(group => group.Id);
        entity.Property(group => group.Id).ValueGeneratedOnAdd();
        entity.Property(group => group.Name).HasMaxLength(255);
        entity.Property(group => group.MigrationId).HasMaxLength(255);

        entity.HasOne(group => group.Quiz)
            .WithMany(quiz => quiz.QuizGroups)
            .HasForeignKey(group => group.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.RootAccount)
            .WithMany()
            .HasForeignKey(group => group.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    private static void ConfigureQuizQuestion(EntityTypeBuilder<QuizQuestion> entity)
    {
        entity.ToTable("QuizQuestions");
        entity.HasKey(question => question.Id);
        entity.Property(question => question.Id).ValueGeneratedOnAdd();
        entity.Property(question => question.QuestionData).HasColumnType("nvarchar(max)");
        entity.Property(question => question.MigrationId).HasMaxLength(255);
        entity.Property(question => question.WorkflowState).HasConversion<int>();

        entity.HasOne(question => question.Quiz)
            .WithMany(quiz => quiz.QuizQuestions)
            .HasForeignKey(question => question.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(question => question.QuizGroup)
            .WithMany(group => group.QuizQuestions)
            .HasForeignKey(question => question.QuizGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(question => question.RootAccount)
            .WithMany()
            .HasForeignKey(question => question.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    private static void ConfigureQuizSubmission(EntityTypeBuilder<QuizSubmission> entity)
    {
        entity.ToTable("QuizSubmissions");
        entity.HasKey(submission => submission.Id);
        entity.Property(submission => submission.Id).ValueGeneratedOnAdd();
        entity.Property(submission => submission.QuizData).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.SubmissionData).HasColumnType("nvarchar(max)");
        entity.Property(submission => submission.TemporaryUserCode).HasMaxLength(255);
        entity.Property(submission => submission.ValidationToken).HasMaxLength(255);
        entity.Property(submission => submission.WorkflowState).HasConversion<int>();

        entity.HasOne(submission => submission.Quiz)
            .WithMany(quiz => quiz.QuizSubmissions)
            .HasForeignKey(submission => submission.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.User)
            .WithMany(user => user.QuizSubmissions)
            .HasForeignKey(submission => submission.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(submission => submission.RootAccount)
            .WithMany()
            .HasForeignKey(submission => submission.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // This stored reference is separate from Submission.QuizSubmissionId.
        entity.HasOne(submission => submission.Submission)
            .WithMany()
            .HasForeignKey(submission => submission.SubmissionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(submission => new { submission.QuizId, submission.UserId });
    }

    private static void ConfigureQuizSubmissionEvent(EntityTypeBuilder<QuizSubmissionEvent> entity)
    {
        entity.ToTable("QuizSubmissionEvents");
        entity.HasKey(eventEntity => eventEntity.Id);
        entity.Property(eventEntity => eventEntity.Id).ValueGeneratedOnAdd();
        entity.Property(eventEntity => eventEntity.EventType).HasMaxLength(64).IsRequired();
        entity.Property(eventEntity => eventEntity.EventData).HasColumnType("nvarchar(max)");

        entity.HasOne(eventEntity => eventEntity.QuizSubmission)
            .WithMany(submission => submission.Events)
            .HasForeignKey(eventEntity => eventEntity.QuizSubmissionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(eventEntity => eventEntity.RootAccount)
            .WithMany()
            .HasForeignKey(eventEntity => eventEntity.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(eventEntity => new { eventEntity.QuizSubmissionId, eventEntity.Attempt });
    }
}
