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

using Domain.Discussions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class DiscussionConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureTopic(modelBuilder);
        ConfigureEntry(modelBuilder.Entity<DiscussionEntry>());
    }

    private static void ConfigureTopic(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DiscussionTopic>();

        entity.ToTable("DiscussionTopics");
        entity.HasKey(topic => topic.Id);
        entity.Property(topic => topic.Id).ValueGeneratedOnAdd();
        entity.Property(topic => topic.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(topic => topic.Title).HasMaxLength(255);
        entity.Property(topic => topic.Message).HasColumnType("nvarchar(max)");
        entity.Property(topic => topic.DiscussionType).HasMaxLength(64);
        entity.Property(topic => topic.ContextCode).HasMaxLength(255);
        entity.Property(topic => topic.MigrationId).HasMaxLength(255);
        entity.Property(topic => topic.AnonymousState).HasMaxLength(64);
        entity.Property(topic => topic.SortOrder).HasMaxLength(16).IsRequired();
        entity.Property(topic => topic.WorkflowState).HasConversion<int>();

        entity.HasOne(topic => topic.RootAccount)
            .WithMany()
            .HasForeignKey(topic => topic.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.User)
            .WithMany()
            .HasForeignKey(topic => topic.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.Editor)
            .WithMany()
            .HasForeignKey(topic => topic.EditorId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.Assignment)
            .WithMany()
            .HasForeignKey(topic => topic.AssignmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.Attachment)
            .WithMany()
            .HasForeignKey(topic => topic.AttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.RootTopic)
            .WithMany(topic => topic.ChildTopics)
            .HasForeignKey(topic => topic.RootTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(topic => topic.GroupCategory)
            .WithMany()
            .HasForeignKey(topic => topic.GroupCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(topic => topic.DiscussionEntries)
            .WithOne(entry => entry.DiscussionTopic)
            .HasForeignKey(entry => entry.DiscussionTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Announcement>().HasBaseType<DiscussionTopic>();
        entity.HasIndex(topic => new { topic.ContextType, topic.ContextId });
    }

    private static void ConfigureEntry(EntityTypeBuilder<DiscussionEntry> entity)
    {
        entity.ToTable("DiscussionEntries");
        entity.HasKey(entry => entry.Id);
        entity.Property(entry => entry.Id).ValueGeneratedOnAdd();
        entity.Property(entry => entry.Message).HasColumnType("nvarchar(max)");
        entity.Property(entry => entry.MigrationId).HasMaxLength(255);
        entity.Property(entry => entry.PinType).HasMaxLength(64);
        entity.Property(entry => entry.LtiId).HasMaxLength(255);
        entity.Property(entry => entry.WorkflowState).HasConversion<int>();

        entity.HasOne(entry => entry.DiscussionTopic)
            .WithMany(topic => topic.DiscussionEntries)
            .HasForeignKey(entry => entry.DiscussionTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.RootAccount)
            .WithMany()
            .HasForeignKey(entry => entry.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.User)
            .WithMany()
            .HasForeignKey(entry => entry.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.Editor)
            .WithMany()
            .HasForeignKey(entry => entry.EditorId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.PinnedBy)
            .WithMany()
            .HasForeignKey(entry => entry.PinnedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.Attachment)
            .WithMany()
            .HasForeignKey(entry => entry.AttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.ParentEntry)
            .WithMany(entry => entry.DiscussionSubentries)
            .HasForeignKey(entry => entry.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.RootEntry)
            .WithMany(entry => entry.FlattenedDiscussionSubentries)
            .HasForeignKey(entry => entry.RootEntryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(entry => entry.QuotedEntry)
            .WithMany()
            .HasForeignKey(entry => entry.QuotedEntryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(entry => entry.DiscussionTopicId);
    }
}
