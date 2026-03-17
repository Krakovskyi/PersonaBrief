using LiteDB;
using PersonaBrief.Data.Models;

namespace PersonaBrief.Data;

public class LiteDbContext : IDisposable
{
    private readonly LiteDatabase _db;

    public LiteDbContext(string connectionString)
    {
        _db = new LiteDatabase(connectionString);
        
        CacheEntries.EnsureIndex(x => x.NormalizedQuery, unique: true);
        CacheEntries.EnsureIndex(x => x.CreatedAtUtc);
        
        SearchHistory.EnsureIndex(x => x.NormalizedQuery);
        SearchHistory.EnsureIndex(x => x.CreatedAtUtc);
    }

    public ILiteCollection<CacheEntry> CacheEntries => _db.GetCollection<CacheEntry>("cache");
    
    public ILiteCollection<SearchHistoryEntry> SearchHistory => _db.GetCollection<SearchHistoryEntry>("history");

    public void Dispose()
    {
        _db?.Dispose();
    }
}
