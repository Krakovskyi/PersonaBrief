using PersonaBrief.Models;

namespace PersonaBrief.Services.Interfaces;

public interface ISearchService
{
    Task<(PersonBrief Result, bool FromCache)> SearchAsync(string query);
}
