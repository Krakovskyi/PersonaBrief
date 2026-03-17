using PersonaBrief.Models;

namespace PersonaBrief.Services.Interfaces;

public interface IAIService
{
    Task<PersonBrief> GetPersonBriefAsync(string query);
    bool IsConfigured();
}
