namespace PersonaBrief.Services.Helpers;

public static class QueryNormalizer
{
    public static string Normalize(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return string.Empty;

        var normalized = query.Trim();
        normalized = normalized.ToLowerInvariant();
        
        while (normalized.Contains("  "))
        {
            normalized = normalized.Replace("  ", " ");
        }

        return normalized;
    }
}
