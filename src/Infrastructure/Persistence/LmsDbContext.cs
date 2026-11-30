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

using Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class LmsDbContext(DbContextOptions<LmsDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        LmsDbContextModelConfiguration.Apply(modelBuilder);
    }
}
