/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Domain.Permissions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configuration.Permissions;

internal static class RoleOverrideConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<RoleOverride>();
        entity.ToTable("RoleOverrides");
        entity.HasKey(item => item.Id);
        entity.Property(item => item.Permission).HasMaxLength(255).IsUnicode(false);
        entity.Property(item => item.ContextType).HasMaxLength(255).IsUnicode(false).IsRequired();
        entity.Property(item => item.Enabled).HasDefaultValue(true);
        entity.Property(item => item.Locked).HasDefaultValue(false);
        entity.Property(item => item.AppliesToSelf).HasDefaultValue(true);
        entity.Property(item => item.AppliesToDescendants).HasDefaultValue(true);
        entity.HasOne(item => item.Context).WithMany().HasForeignKey(item => item.ContextId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.Role).WithMany().HasForeignKey(item => item.RoleId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(item => item.RootAccount).WithMany().HasForeignKey(item => item.RootAccountId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(item => new { item.ContextId, item.ContextType, item.RoleId, item.Permission })
            .IsUnique().HasFilter("[Permission] IS NOT NULL");
    }
}
