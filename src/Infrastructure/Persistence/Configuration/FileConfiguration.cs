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

using Domain.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class FileConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureFolder(modelBuilder.Entity<Folder>());
        ConfigureAttachment(modelBuilder.Entity<Attachment>());
    }

    private static void ConfigureFolder(EntityTypeBuilder<Folder> entity)
    {
        entity.ToTable("Folders");
        entity.HasKey(folder => folder.Id);
        entity.Property(folder => folder.Id).ValueGeneratedOnAdd();
        entity.Property(folder => folder.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(folder => folder.Name).HasMaxLength(255).IsRequired();
        entity.Property(folder => folder.FullName).HasMaxLength(1024);
        entity.Property(folder => folder.WorkflowState).HasConversion<int>();

        entity.HasOne(folder => folder.ParentFolder)
            .WithMany(folder => folder.SubFolders)
            .HasForeignKey(folder => folder.ParentFolderId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(folder => new { folder.ContextType, folder.ContextId });
        entity.HasIndex(folder => new { folder.ParentFolderId, folder.Name });
    }

    private static void ConfigureAttachment(EntityTypeBuilder<Attachment> entity)
    {
        entity.ToTable("Attachments");
        entity.HasKey(attachment => attachment.Id);
        entity.Property(attachment => attachment.Id).ValueGeneratedOnAdd();
        entity.Property(attachment => attachment.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(attachment => attachment.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(attachment => attachment.Filename).HasMaxLength(1024);
        entity.Property(attachment => attachment.DisplayName).HasMaxLength(1024).IsRequired();
        entity.Property(attachment => attachment.ContentType).HasMaxLength(255);
        entity.Property(attachment => attachment.Namespace).HasMaxLength(255);
        entity.Property(attachment => attachment.Category).HasMaxLength(64).IsRequired();
        entity.Property(attachment => attachment.VisibilityLevel).HasMaxLength(64).IsRequired();
        entity.Property(attachment => attachment.FileState).HasMaxLength(64).IsRequired();
        entity.Property(attachment => attachment.WorkflowState).HasConversion<int>();
        entity.HasIndex(attachment => attachment.Uuid).IsUnique();

        entity.HasOne(attachment => attachment.RootAccount)
            .WithMany()
            .HasForeignKey(attachment => attachment.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(attachment => attachment.User)
            .WithMany()
            .HasForeignKey(attachment => attachment.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(attachment => attachment.Folder)
            .WithMany(folder => folder.FileAttachments)
            .HasForeignKey(attachment => attachment.FolderId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(attachment => attachment.RootAttachment)
            .WithMany(attachment => attachment.Children)
            .HasForeignKey(attachment => attachment.RootAttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(attachment => attachment.ReplacementAttachment)
            .WithMany(attachment => attachment.ReplacedAttachments)
            .HasForeignKey(attachment => attachment.ReplacementAttachmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(attachment => new { attachment.ContextType, attachment.ContextId });
        entity.HasIndex(attachment => attachment.FolderId);
    }
}
