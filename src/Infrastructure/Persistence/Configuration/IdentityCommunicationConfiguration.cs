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

using Domain.Authentication;
using Domain.Communication;
using Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

internal static class IdentityCommunicationConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        ConfigureAuthenticationProvider(modelBuilder.Entity<AuthenticationProvider>());
        ConfigurePseudonym(modelBuilder.Entity<Pseudonym>());
        ConfigureCommunicationChannel(modelBuilder.Entity<CommunicationChannel>());
        ConfigureNotification(modelBuilder.Entity<Notification>());
        ConfigureNotificationPolicy(modelBuilder.Entity<NotificationPolicy>());
    }

    private static void ConfigureAuthenticationProvider(EntityTypeBuilder<AuthenticationProvider> entity)
    {
        entity.ToTable("AuthenticationProviders");
        entity.HasKey(provider => provider.Id);
        entity.Property(provider => provider.Id).ValueGeneratedOnAdd();
        entity.Property(provider => provider.AuthType).HasMaxLength(255).IsRequired();
        entity.Property(provider => provider.WorkflowState).HasConversion<int>();

        entity.HasOne(provider => provider.Account)
            .WithMany(account => account.AuthenticationProviders)
            .HasForeignKey(provider => provider.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePseudonym(EntityTypeBuilder<Pseudonym> entity)
    {
        entity.ToTable("Pseudonyms");
        entity.HasKey(pseudonym => pseudonym.Id);
        entity.Property(pseudonym => pseudonym.Id).ValueGeneratedOnAdd();
        entity.Property(pseudonym => pseudonym.UniqueId).HasMaxLength(255).IsRequired();
        entity.Property(pseudonym => pseudonym.SisUserId).HasMaxLength(255);
        entity.Property(pseudonym => pseudonym.IntegrationId).HasMaxLength(255);
        entity.Property(pseudonym => pseudonym.DeclaredUserType).HasMaxLength(255);
        entity.Property(pseudonym => pseudonym.WorkflowState).HasConversion<int>();

        entity.HasOne(pseudonym => pseudonym.User)
            .WithMany(user => user.Pseudonyms)
            .HasForeignKey(pseudonym => pseudonym.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pseudonym => pseudonym.Account)
            .WithMany(account => account.Pseudonyms)
            .HasForeignKey(pseudonym => pseudonym.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pseudonym => pseudonym.AuthenticationProvider)
            .WithMany(provider => provider.Pseudonyms)
            .HasForeignKey(pseudonym => pseudonym.AuthenticationProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pseudonym => pseudonym.CommunicationChannel)
            .WithMany()
            .HasForeignKey(pseudonym => pseudonym.CommunicationChannelId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pseudonym => pseudonym.SisCommunicationChannel)
            .WithMany()
            .HasForeignKey(pseudonym => pseudonym.SisCommunicationChannelId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(pseudonym => new { pseudonym.AccountId, pseudonym.UniqueId }).IsUnique();
    }

    private static void ConfigureCommunicationChannel(EntityTypeBuilder<CommunicationChannel> entity)
    {
        entity.ToTable("CommunicationChannels");
        entity.HasKey(channel => channel.Id);
        entity.Property(channel => channel.Id).ValueGeneratedOnAdd();
        entity.Property(channel => channel.Path).HasMaxLength(255).IsRequired();
        entity.Property(channel => channel.PathType).HasConversion<int>();
        entity.Property(channel => channel.WorkflowState).HasConversion<int>();

        entity.HasOne(channel => channel.User)
            .WithMany(user => user.CommunicationChannels)
            .HasForeignKey(channel => channel.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(channel => channel.Pseudonym)
            .WithMany(pseudonym => pseudonym.CommunicationChannels)
            .HasForeignKey(channel => channel.PseudonymId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(channel => new { channel.UserId, channel.Path });
    }

    private static void ConfigureNotification(EntityTypeBuilder<Notification> entity)
    {
        entity.ToTable("Notifications");
        entity.HasKey(notification => notification.Id);
        entity.Property(notification => notification.Id).ValueGeneratedOnAdd();
        entity.Property(notification => notification.Name).HasMaxLength(255).IsRequired();
        entity.Property(notification => notification.Category).HasMaxLength(255).IsRequired();
        entity.Property(notification => notification.Subject).HasMaxLength(255).IsRequired();

    }

    private static void ConfigureNotificationPolicy(EntityTypeBuilder<NotificationPolicy> entity)
    {
        entity.ToTable("NotificationPolicies");
        entity.HasKey(policy => policy.Id);
        entity.Property(policy => policy.Id).ValueGeneratedOnAdd();
        entity.Property(policy => policy.Frequency).HasConversion<int>().IsRequired();

        entity.HasOne(policy => policy.Notification)
            .WithMany(notification => notification.NotificationPolicies)
            .HasForeignKey(policy => policy.NotificationId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(policy => policy.CommunicationChannel)
            .WithMany(channel => channel.NotificationPolicies)
            .HasForeignKey(policy => policy.CommunicationChannelId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(policy => new { policy.NotificationId, policy.CommunicationChannelId });
    }
}
