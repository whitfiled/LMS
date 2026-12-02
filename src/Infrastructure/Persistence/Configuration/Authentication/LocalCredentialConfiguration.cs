/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Infrastructure.Security.Authentication;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configuration.Authentication;

internal static class LocalCredentialConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<LocalCredential>();
        entity.ToTable("LocalCredentials");
        entity.HasKey(item => item.PseudonymId);
        entity.Property(item => item.PseudonymId).ValueGeneratedNever();
        entity.Property(item => item.PasswordHash).HasMaxLength(512).IsRequired();
        entity.Property(item => item.SecurityStamp).HasMaxLength(64).IsRequired();
        entity.HasOne(item => item.Pseudonym).WithOne().HasForeignKey<LocalCredential>(item => item.PseudonymId).OnDelete(DeleteBehavior.Restrict);
    }
}
