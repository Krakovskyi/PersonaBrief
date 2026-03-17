using LiteDB;

namespace PersonaBrief.Data.Models;

public class SearchHistoryEntry
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    public string Query { get; set; } = string.Empty;
    
    public string NormalizedQuery { get; set; } = string.Empty;
    
    public DateTime CreatedAtUtc { get; set; }
}
