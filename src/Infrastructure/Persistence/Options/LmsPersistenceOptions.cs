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

namespace Infrastructure.Persistence.Options;

public sealed class LmsPersistenceOptions
{
    public const string ConnectionStringName = "Lms";

    public string ConnectionString { get; set; } = string.Empty;
}
