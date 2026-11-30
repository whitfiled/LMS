namespace Lms.UI.Themes;

public static class BrandingLoader
{
    public static async Task<BrandingCatalog> LoadAsync(HttpClient client, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(client);

        var groups = await client.GetFromJsonAsync("_content/Lms.UI/styles/themes/branding.json", BrandingJsonContext.Default.BrandingGroups, cancellationToken);

        if (groups is null)
        {
            throw new InvalidOperationException("The branding JSON must contain an array of groups.");
        }

        return new BrandingCatalog(groups);
    }
}
