using PersonaBrief.Data;
using PersonaBrief.Data.Models;
using PersonaBrief.Models;
using PersonaBrief.Services.Interfaces;

namespace PersonaBrief.Services.Implementation;

public class CacheService : ICacheService
{
    private readonly LiteDbContext _context;
    private readonly ILogger<CacheService> _logger;

    public CacheService(LiteDbContext context, ILogger<CacheService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PersonBrief?> GetCachedAsync(string normalizedQuery)
    {
        return await Task.Run(() =>
        {
            try
            {
                var cached = _context.CacheEntries
                    .FindOne(c => c.NormalizedQuery == normalizedQuery);

                if (cached == null)
                {
                    _logger.LogDebug("Cache miss for: {Query}", normalizedQuery);
                    return null;
                }

                _logger.LogInformation("Cache hit for: {Query}", normalizedQuery);

                return new PersonBrief
                {
                    Name = cached.Name,
                    Company = cached.Company,
                    CurrentRole = cached.CurrentRole,
                    KeyThings = cached.KeyThings,
                    PastRoles = cached.PastRoles,
                    Sources = cached.Sources
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cache for: {Query}", normalizedQuery);
                return null;
            }
        });
    }

    public async Task SaveAsync(string originalQuery, string normalizedQuery, PersonBrief brief)
    {
        await Task.Run(() =>
        {
            try
            {
                var existing = _context.CacheEntries
                    .FindOne(c => c.NormalizedQuery == normalizedQuery);

                if (existing != null)
                {
                    _logger.LogWarning("Cache entry already exists for: {Query}", normalizedQuery);
                    return;
                }

                var cacheEntry = new CacheEntry
                {
                    NormalizedQuery = normalizedQuery,
                    OriginalQuery = originalQuery,
                    Name = brief.Name,
                    Company = brief.Company,
                    CurrentRole = brief.CurrentRole,
                    KeyThings = brief.KeyThings,
                    PastRoles = brief.PastRoles,
                    Sources = brief.Sources,
                    CreatedAtUtc = DateTime.UtcNow,
                    LastAccessedAtUtc = DateTime.UtcNow
                };

                _context.CacheEntries.Insert(cacheEntry);

                _logger.LogInformation("Cached result for: {Query}", normalizedQuery);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving cache for: {Query}", normalizedQuery);
            }
        });
    }

    public async Task UpdateLastAccessedAsync(string normalizedQuery)
    {
        await Task.Run(() =>
        {
            try
            {
                var cached = _context.CacheEntries
                    .FindOne(c => c.NormalizedQuery == normalizedQuery);

                if (cached != null)
                {
                    cached.LastAccessedAtUtc = DateTime.UtcNow;
                    _context.CacheEntries.Update(cached);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating LastAccessed for: {Query}", normalizedQuery);
            }
        });
    }
}
