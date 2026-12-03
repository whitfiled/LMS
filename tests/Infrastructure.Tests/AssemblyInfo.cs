/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

using Xunit;

// SQL integration tests share one LocalDB and use serializable transactions.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
