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

using Domain.Assessments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class AssessmentConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureQuestionBank(modelBuilder.Entity<AssessmentQuestionBank>());
        ConfigureQuestion(modelBuilder.Entity<AssessmentQuestion>());
        ConfigureQuestionBankUser(modelBuilder.Entity<AssessmentQuestionBankUser>());
    }

    private static void ConfigureQuestionBank(EntityTypeBuilder<AssessmentQuestionBank> entity)
    {
        entity.ToTable("AssessmentQuestionBanks");
        entity.HasKey(bank => bank.Id);
        entity.Property(bank => bank.Id).ValueGeneratedOnAdd();
        entity.Property(bank => bank.ContextType).HasMaxLength(64);
        entity.Property(bank => bank.Title).HasMaxLength(255);
        entity.Property(bank => bank.MigrationId).HasMaxLength(255);
        entity.Property(bank => bank.WorkflowState).HasConversion<int>();

        entity.HasOne(bank => bank.RootAccount)
            .WithMany()
            .HasForeignKey(bank => bank.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(bank => bank.AssessmentQuestions)
            .WithOne(question => question.AssessmentQuestionBank)
            .HasForeignKey(question => question.AssessmentQuestionBankId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(bank => bank.AssessmentQuestionBankUsers)
            .WithOne(link => link.AssessmentQuestionBank)
            .HasForeignKey(link => link.AssessmentQuestionBankId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(bank => bank.QuizGroups)
            .WithOne(group => group.AssessmentQuestionBank)
            .HasForeignKey(group => group.AssessmentQuestionBankId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(bank => new { bank.ContextType, bank.ContextId });
    }

    private static void ConfigureQuestion(EntityTypeBuilder<AssessmentQuestion> entity)
    {
        entity.ToTable("AssessmentQuestions");
        entity.HasKey(question => question.Id);
        entity.Property(question => question.Id).ValueGeneratedOnAdd();
        entity.Property(question => question.Name).HasMaxLength(255);
        entity.Property(question => question.QuestionData).HasColumnType("nvarchar(max)");
        entity.Property(question => question.MigrationId).HasMaxLength(255);
        entity.Property(question => question.WorkflowState).HasConversion<int>();

        entity.HasOne(question => question.RootAccount)
            .WithMany()
            .HasForeignKey(question => question.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(question => question.QuizQuestions)
            .WithOne(quizQuestion => quizQuestion.AssessmentQuestion)
            .HasForeignKey(quizQuestion => quizQuestion.AssessmentQuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(question => new { question.AssessmentQuestionBankId, question.Position });
    }

    private static void ConfigureQuestionBankUser(EntityTypeBuilder<AssessmentQuestionBankUser> entity)
    {
        entity.ToTable("AssessmentQuestionBankUsers");
        entity.HasKey(link => link.Id);
        entity.Property(link => link.Id).ValueGeneratedOnAdd();

        entity.HasOne(link => link.User)
            .WithMany(user => user.AssessmentQuestionBankUsers)
            .HasForeignKey(link => link.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Canvas does not justify an invented unique composite constraint here.
    }
}
