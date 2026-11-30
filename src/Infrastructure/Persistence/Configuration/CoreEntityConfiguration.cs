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

using Domain.Accounts;
using Domain.Courses;
using Domain.Enrollments;
using Domain.Roles;
using Domain.Terms;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class CoreEntityConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureAccount(modelBuilder.Entity<Account>());
        ConfigureAccountUser(modelBuilder.Entity<AccountUser>());
        ConfigureCourse(modelBuilder.Entity<Course>());
        ConfigureCourseSection(modelBuilder.Entity<CourseSection>());
        ConfigureEnrollment(modelBuilder);
        ConfigureEnrollmentTerm(modelBuilder.Entity<EnrollmentTerm>());
        ConfigureRole(modelBuilder.Entity<Role>());
        ConfigureUser(modelBuilder.Entity<User>());
    }

    private static void ConfigureAccount(EntityTypeBuilder<Account> entity)
    {
        entity.ToTable("Accounts");
        entity.HasKey(account => account.Id);
        entity.Property(account => account.Id).ValueGeneratedOnAdd();
        entity.Property(account => account.Name).HasMaxLength(255).IsRequired();
        entity.Property(account => account.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(account => account.SisSourceId).HasMaxLength(255);
        entity.Property(account => account.DefaultLocale).HasMaxLength(32);
        entity.Property(account => account.DefaultTimeZone).HasMaxLength(128);
        entity.Property(account => account.WorkflowState).HasConversion<int>();
        entity.HasIndex(account => account.Uuid).IsUnique();

        entity.HasOne(account => account.ParentAccount)
            .WithMany(account => account.SubAccounts)
            .HasForeignKey(account => account.ParentAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(account => account.RootAccount)
            .WithMany()
            .HasForeignKey(account => account.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(account => account.Courses);
        entity.Ignore(account => account.EnrollmentTerms);
        entity.Ignore(account => account.AccountUsers);
        entity.Ignore(account => account.Roles);
        entity.Ignore(account => account.Enrollments);
    }

    private static void ConfigureAccountUser(EntityTypeBuilder<AccountUser> entity)
    {
        entity.ToTable("AccountUsers");
        entity.HasKey(accountUser => accountUser.Id);
        entity.Property(accountUser => accountUser.Id).ValueGeneratedOnAdd();
        entity.Property(accountUser => accountUser.WorkflowState).HasConversion<int>();

        entity.HasOne(accountUser => accountUser.Account)
            .WithMany(account => account.AccountUsers)
            .HasForeignKey(accountUser => accountUser.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(accountUser => accountUser.User)
            .WithMany(user => user.AccountUsers)
            .HasForeignKey(accountUser => accountUser.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(accountUser => accountUser.Role)
            .WithMany(role => role.AccountUsers)
            .HasForeignKey(accountUser => accountUser.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(accountUser => new { accountUser.AccountId, accountUser.UserId });
    }

    private static void ConfigureCourse(EntityTypeBuilder<Course> entity)
    {
        entity.ToTable("Courses");
        entity.HasKey(course => course.Id);
        entity.Property(course => course.Id).ValueGeneratedOnAdd();
        entity.Property(course => course.Name).HasMaxLength(255).IsRequired();
        entity.Property(course => course.CourseCode).HasMaxLength(255).IsRequired();
        entity.Property(course => course.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(course => course.SisSourceId).HasMaxLength(255);
        entity.Property(course => course.IntegrationId).HasMaxLength(255);
        entity.Property(course => course.Locale).HasMaxLength(32);
        entity.Property(course => course.TimeZone).HasMaxLength(128);
        entity.Property(course => course.WorkflowState).HasConversion<int>();
        entity.HasIndex(course => course.Uuid).IsUnique();
        entity.HasIndex(course => new { course.AccountId, course.CourseCode });

        entity.HasOne(course => course.Account)
            .WithMany(account => account.Courses)
            .HasForeignKey(course => course.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(course => course.RootAccount)
            .WithMany()
            .HasForeignKey(course => course.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(course => course.EnrollmentTerm)
            .WithMany(term => term.Courses)
            .HasForeignKey(course => course.EnrollmentTermId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(course => course.Enrollments);
        entity.Ignore(course => course.CourseSections);
    }

    private static void ConfigureCourseSection(EntityTypeBuilder<CourseSection> entity)
    {
        entity.ToTable("CourseSections");
        entity.HasKey(section => section.Id);
        entity.Property(section => section.Id).ValueGeneratedOnAdd();
        entity.Property(section => section.Name).HasMaxLength(255).IsRequired();
        entity.Property(section => section.SisSourceId).HasMaxLength(255);
        entity.Property(section => section.IntegrationId).HasMaxLength(255);
        entity.Property(section => section.WorkflowState).HasConversion<int>();

        entity.HasOne(section => section.Course)
            .WithMany(course => course.CourseSections)
            .HasForeignKey(section => section.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(section => section.RootAccount)
            .WithMany()
            .HasForeignKey(section => section.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(section => section.EnrollmentTerm)
            .WithMany(term => term.CourseSections)
            .HasForeignKey(section => section.EnrollmentTermId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(section => section.NonxlistCourse)
            .WithMany()
            .HasForeignKey(section => section.NonxlistCourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(section => section.Enrollments);
    }

    private static void ConfigureEnrollment(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Enrollment>();

        entity.ToTable("Enrollments");
        entity.HasKey(enrollment => enrollment.Id);
        entity.Property(enrollment => enrollment.Id).ValueGeneratedOnAdd();
        entity.Property(enrollment => enrollment.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(enrollment => enrollment.WorkflowState).HasConversion<int>();
        entity.HasIndex(enrollment => enrollment.Uuid).IsUnique();

        entity.HasOne(enrollment => enrollment.User)
            .WithMany(user => user.Enrollments)
            .HasForeignKey(enrollment => enrollment.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.Course)
            .WithMany(course => course.Enrollments)
            .HasForeignKey(enrollment => enrollment.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.CourseSection)
            .WithMany(section => section.Enrollments)
            .HasForeignKey(enrollment => enrollment.CourseSectionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.RootAccount)
            .WithMany(account => account.Enrollments)
            .HasForeignKey(enrollment => enrollment.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.Role)
            .WithMany(role => role.Enrollments)
            .HasForeignKey(enrollment => enrollment.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.SisPseudonym)
            .WithMany(pseudonym => pseudonym.SisEnrollments)
            .HasForeignKey(enrollment => enrollment.SisPseudonymId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(enrollment => enrollment.AssociatedUser)
            .WithMany()
            .HasForeignKey(enrollment => enrollment.AssociatedUserId)
            .OnDelete(DeleteBehavior.Restrict);


        modelBuilder.Entity<DesignerEnrollment>().HasBaseType<Enrollment>();
        modelBuilder.Entity<ObserverEnrollment>().HasBaseType<Enrollment>();
        modelBuilder.Entity<StudentEnrollment>().HasBaseType<Enrollment>();
        modelBuilder.Entity<StudentViewEnrollment>().HasBaseType<StudentEnrollment>();
        modelBuilder.Entity<TaEnrollment>().HasBaseType<Enrollment>();
        modelBuilder.Entity<TeacherEnrollment>().HasBaseType<Enrollment>();
    }

    private static void ConfigureEnrollmentTerm(EntityTypeBuilder<EnrollmentTerm> entity)
    {
        entity.ToTable("EnrollmentTerms");
        entity.HasKey(term => term.Id);
        entity.Property(term => term.Id).ValueGeneratedOnAdd();
        entity.Property(term => term.Name).HasMaxLength(255).IsRequired();
        entity.Property(term => term.SisSourceId).HasMaxLength(255);
        entity.Property(term => term.WorkflowState).HasConversion<int>();

        entity.HasOne(term => term.RootAccount)
            .WithMany(account => account.EnrollmentTerms)
            .HasForeignKey(term => term.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(term => term.Courses);
        entity.Ignore(term => term.CourseSections);
    }

    private static void ConfigureRole(EntityTypeBuilder<Role> entity)
    {
        entity.ToTable("Roles");
        entity.HasKey(role => role.Id);
        entity.Property(role => role.Id).ValueGeneratedOnAdd();
        entity.Property(role => role.Name).HasMaxLength(255).IsRequired();
        entity.Property(role => role.BaseRoleType).HasConversion<int>();
        entity.Property(role => role.WorkflowState).HasConversion<int>();

        entity.HasOne(role => role.Account)
            .WithMany(account => account.Roles)
            .HasForeignKey(role => role.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(role => role.RootAccount)
            .WithMany()
            .HasForeignKey(role => role.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(role => role.AccountUsers);
        entity.Ignore(role => role.Enrollments);
    }

    private static void ConfigureUser(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("Users");
        entity.HasKey(user => user.Id);
        entity.Property(user => user.Id).ValueGeneratedOnAdd();
        entity.Property(user => user.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(user => user.Name).HasMaxLength(255).IsRequired();
        entity.Property(user => user.ShortName).HasMaxLength(255);
        entity.Property(user => user.SortableName).HasMaxLength(255);
        entity.Property(user => user.Locale).HasMaxLength(32);
        entity.Property(user => user.TimeZone).HasMaxLength(128);
        entity.Property(user => user.Pronouns).HasMaxLength(255);
        entity.Property(user => user.WorkflowState).HasConversion<int>();
        entity.HasIndex(user => user.Uuid).IsUnique();

        entity.Ignore(user => user.Pseudonyms);
    }
}
