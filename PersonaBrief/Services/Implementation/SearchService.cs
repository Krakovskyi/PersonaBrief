using PersonaBrief.Data;
using PersonaBrief.Data.Models;
using PersonaBrief.Models;
using PersonaBrief.Services.Helpers;
using PersonaBrief.Services.Interfaces;

namespace PersonaBrief.Services.Implementation;

public class SearchService : ISearchService
{
    private readonly ICacheService _cacheService;
    private readonly IAIService _aiService;
    private readonly LiteDbContext _context;
    private readonly ILogger<SearchService> _logger;

    public SearchService(
        ICacheService cacheService,
        IAIService aiService,
        LiteDbContext context,
        ILogger<SearchService> logger)
    {
        _cacheService = cacheService;
        _aiService = aiService;
        _context = context;
        _logger = logger;
    }

    public async Task<(PersonBrief Result, bool FromCache)> SearchAsync(string query)
    {
        _logger.LogInformation("Search request: {Query}", query);

        var normalized = QueryNormalizer.Normalize(query);
        _logger.LogDebug("Normalized query: {Normalized}", normalized);

        var cached = await _cacheService.GetCachedAsync(normalized);
        if (cached != null)
        {
            _logger.LogInformation("Cache HIT for: {Query}", query);
            
            _ = Task.Run(async () => await _cacheService.UpdateLastAccessedAsync(normalized));
            
            return (cached, true);
        }

        _logger.LogInformation("Cache MISS for: {Query}", query);

        var personBrief = await _aiService.GetPersonBriefAsync(query);

        _ = Task.Run(async () => 
        {
            try
            {
                await _cacheService.SaveAsync(query, normalized, personBrief);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save cache for: {Query}", query);
            }
        });

        _ = Task.Run(() =>
        {
            try
            {
                var historyEntry = new SearchHistoryEntry
                {
                    Query = query,
                    NormalizedQuery = normalized,
                    CreatedAtUtc = DateTime.UtcNow
                };
                
                _context.SearchHistory.Insert(historyEntry);
                
                _logger.LogDebug("Saved to search history: {Query}", query);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save search history for: {Query}", query);
            }
        });

        return (personBrief, false);
    }
}
