namespace ScaleCart.Web.Infrastructure;

public static class ProductImageUrl
{
    public static string? Normalize(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return null;

        var trimmed = imageUrl.Trim();
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        return trimmed.StartsWith('/') ? trimmed : $"/{trimmed}";
    }
}
