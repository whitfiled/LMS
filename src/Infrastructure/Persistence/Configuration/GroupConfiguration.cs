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

using Domain.Groups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class GroupConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureGroup(modelBuilder.Entity<Group>());
        ConfigureGroupCategory(modelBuilder.Entity<GroupCategory>());
        ConfigureGroupMembership(modelBuilder.Entity<GroupMembership>());
    }

    private static void ConfigureGroup(EntityTypeBuilder<Group> entity)
    {
        entity.ToTable("Groups");
        entity.HasKey(group => group.Id);
        entity.Property(group => group.Id).ValueGeneratedOnAdd();
        entity.Property(group => group.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(group => group.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(group => group.Name).HasMaxLength(255);
        entity.Property(group => group.JoinLevel).HasMaxLength(64);
        entity.Property(group => group.DefaultView).HasMaxLength(64);
        entity.Property(group => group.MigrationId).HasMaxLength(255);
        entity.Property(group => group.SisSourceId).HasMaxLength(255);
        entity.Property(group => group.LtiContextId).HasMaxLength(255);
        entity.Property(group => group.WorkflowState).HasConversion<int>();
        entity.HasIndex(group => group.Uuid).IsUnique();

        entity.HasOne(group => group.Account)
            .WithMany()
            .HasForeignKey(group => group.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.RootAccount)
            .WithMany()
            .HasForeignKey(group => group.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(group => group.GroupCategory)
            .WithMany(category => category.Groups)
            .HasForeignKey(group => group.GroupCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Ignore(group => group.Leader);
        entity.Ignore(group => group.AvatarAttachment);
        entity.HasIndex(group => new { group.ContextType, group.ContextId });
    }

    private static void ConfigureGroupCategory(EntityTypeBuilder<GroupCategory> entity)
    {
        entity.ToTable("GroupCategories");
        entity.HasKey(category => category.Id);
        entity.Property(category => category.Id).ValueGeneratedOnAdd();
        entity.Property(category => category.ContextType).HasMaxLength(64).IsRequired();
        entity.Property(category => category.Name).HasMaxLength(255);
        entity.Property(category => category.Role).HasMaxLength(64);
        entity.Property(category => category.SelfSignup).HasMaxLength(64);
        entity.Property(category => category.AutoLeader).HasMaxLength(64);
        entity.Property(category => category.SisSourceId).HasMaxLength(255);

        entity.HasOne(category => category.RootAccount)
            .WithMany()
            .HasForeignKey(category => category.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(category => category.Assignments)
            .WithOne(assignment => assignment.GroupCategory)
            .HasForeignKey(assignment => assignment.GroupCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(category => new { category.ContextType, category.ContextId });
    }

    private static void ConfigureGroupMembership(EntityTypeBuilder<GroupMembership> entity)
    {
        entity.ToTable("GroupMemberships");
        entity.HasKey(membership => membership.Id);
        entity.Property(membership => membership.Id).ValueGeneratedOnAdd();
        entity.Property(membership => membership.Uuid).HasMaxLength(255).IsRequired();
        entity.Property(membership => membership.WorkflowState).HasConversion<int>();

        entity.HasOne(membership => membership.Group)
            .WithMany(group => group.GroupMemberships)
            .HasForeignKey(membership => membership.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(membership => membership.User)
            .WithMany(user => user.GroupMemberships)
            .HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(membership => membership.RootAccount)
            .WithMany()
            .HasForeignKey(membership => membership.RootAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(membership => new { membership.GroupId, membership.UserId }).IsUnique();
    }
}
