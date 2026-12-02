/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Preferences;

internal static class UserNavigationPreferenceConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<UserNavigationPreference>();
        entity.ToTable("UserNavigationPreferences");
        entity.HasKey(item => item.UserId);
        entity.Property(item => item.UserId).ValueGeneratedNever();
        entity.HasOne(item => item.User).WithOne().HasForeignKey<UserNavigationPreference>(item => item.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
