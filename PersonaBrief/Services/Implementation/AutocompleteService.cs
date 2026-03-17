using PersonaBrief.Data;
using PersonaBrief.Services.Helpers;
using PersonaBrief.Services.Interfaces;

namespace PersonaBrief.Services.Implementation;

public class AutocompleteService : IAutocompleteService
{
    private readonly LiteDbContext _context;
    private readonly ILogger<AutocompleteService> _logger;

    public AutocompleteService(LiteDbContext context, ILogger<AutocompleteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<string>> GetSuggestionsAsync(string partialQuery)
    {
        if (string.IsNullOrWhiteSpace(partialQuery) || partialQuery.Length < 2)
        {
            return new List<string>();
        }

        return await Task.Run(() =>
        {
            try
            {
                var normalized = QueryNormalizer.Normalize(partialQuery);
                
                var suggestions = _context.SearchHistory
                    .Query()
                    .Where(h => h.NormalizedQuery.StartsWith(normalized))
                    .OrderByDescending(h => h.CreatedAtUtc)
                    .Select(h => h.Query)
                    .Limit(10)
                    .ToList()
                    .Distinct()
                    .ToList();

                _logger.LogDebug("Found {Count} suggestions for: {Query}", suggestions.Count, partialQuery);
                
                return suggestions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting suggestions for: {Query}", partialQuery);
                return new List<string>();
            }
        });
    }
}
