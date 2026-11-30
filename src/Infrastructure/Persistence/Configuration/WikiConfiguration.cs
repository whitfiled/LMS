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

using Domain.Pages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class WikiConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureWiki(modelBuilder.Entity<Wiki>());
        ConfigureWikiPage(modelBuilder.Entity<WikiPage>());
    }

    private static void ConfigureWiki(EntityTypeBuilder<Wiki> entity)
    {
        entity.ToTable("Wikis");
        entity.HasKey(wiki => wiki.Id);
        entity.Property(wiki => wiki.Id).ValueGeneratedOnAdd();
        entity.Property(wiki => wiki.Title).HasMaxLength(255).IsRequired();
        entity.Property(wiki => wiki.FrontPageUrl).HasMaxLength(2048);

        entity.HasOne(wiki => wiki.RootAccount)
            .WithMany()
            .HasForeignKey(wiki => wiki.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // Course.WikiId and Group.WikiId are the owning references. Wiki has
        // no invented CourseId or GroupId scalar property.
        entity.HasOne(wiki => wiki.Course)
            .WithOne(course => course.Wiki)
            .HasForeignKey<Domain.Courses.Course>(course => course.WikiId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(wiki => wiki.Group)
            .WithOne(group => group.Wiki)
            .HasForeignKey<Domain.Groups.Group>(group => group.WikiId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(wiki => wiki.WikiPages)
            .WithOne(page => page.Wiki)
            .HasForeignKey(page => page.WikiId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureWikiPage(EntityTypeBuilder<WikiPage> entity)
    {
        entity.ToTable("WikiPages");
        entity.HasKey(page => page.Id);
        entity.Property(page => page.Id).ValueGeneratedOnAdd();
        entity.Property(page => page.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(page => page.Title).HasMaxLength(255).IsRequired();
        entity.Property(page => page.Body).HasColumnType("nvarchar(max)");
        entity.Property(page => page.Url).HasMaxLength(2048).IsRequired();
        entity.Property(page => page.EditingRoles).HasMaxLength(255);
        entity.Property(page => page.WorkflowState).HasConversion<int>();

        entity.HasOne(page => page.RootAccount)
            .WithMany()
            .HasForeignKey(page => page.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(page => page.User)
            .WithMany()
            .HasForeignKey(page => page.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(page => new { page.WikiId, page.Url }).IsUnique();
        entity.HasIndex(page => new { page.ContextType, page.ContextId });
    }
}
