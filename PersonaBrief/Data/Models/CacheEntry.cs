using LiteDB;
using PersonaBrief.Models;

namespace PersonaBrief.Data.Models;

public class CacheEntry
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    public string NormalizedQuery { get; set; } = string.Empty;
    
    public string OriginalQuery { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string CurrentRole { get; set; } = string.Empty;
    
    public List<string> KeyThings { get; set; } = new();
    public List<string> PastRoles { get; set; } = new();
    public List<SourceItem> Sources { get; set; } = new();
    
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastAccessedAtUtc { get; set; }
}
