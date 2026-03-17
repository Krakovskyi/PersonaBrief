using PersonaBrief.Models;

namespace PersonaBrief.Services.Interfaces;

public interface ICacheService
{
    Task<PersonBrief?> GetCachedAsync(string normalizedQuery);
    Task SaveAsync(string originalQuery, string normalizedQuery, PersonBrief brief);
    Task UpdateLastAccessedAsync(string normalizedQuery);
}
