/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

namespace Application.Preferences;

public interface IUserNavigationPreferenceStore
{
    Task<bool> GetCollapsedAsync(long userId, CancellationToken cancellationToken);

    Task SetCollapsedAsync(long userId, bool collapsed, CancellationToken cancellationToken);
}
