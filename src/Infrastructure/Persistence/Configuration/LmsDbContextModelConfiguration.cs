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

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Configuration;

internal static class LmsDbContextModelConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        // Explicit entity configurations are added here after each mapping has
        // been reviewed against the selected SQL Server schema.
    }
}
