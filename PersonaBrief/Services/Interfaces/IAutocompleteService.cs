namespace PersonaBrief.Services.Interfaces;

public interface IAutocompleteService
{
    Task<List<string>> GetSuggestionsAsync(string partialQuery);
}
