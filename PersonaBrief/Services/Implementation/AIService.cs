using Microsoft.Extensions.Options;
using PersonaBrief.Configuration;
using PersonaBrief.Models;
using PersonaBrief.Services.Interfaces;
using System.Text.RegularExpressions;

namespace PersonaBrief.Services.Implementation;

public class AIService : IAIService
{
    private readonly DuckDuckGoSearchService _searchService;
    private readonly AISettings _settings;
    private readonly ILogger<AIService> _logger;

    public AIService(
        DuckDuckGoSearchService searchService,
        IOptions<AISettings> settings,
        ILogger<AIService> logger)
    {
        _searchService = searchService;
        _settings = settings.Value;
        _logger = logger;
    }

    public bool IsConfigured()
    {
        return true;
    }

    public async Task<PersonBrief> GetPersonBriefAsync(string query)
    {
        try
        {
            _logger.LogInformation("Processing search for: {Query}", query);
            
            var searchResults = await _searchService.SearchAsync(query, _settings.MaxResults);
            
            if (!searchResults.Any())
            {
                _logger.LogWarning("No search results found for: {Query}", query);
                return CreateEmptyBrief(query);
            }
            
            return BuildPersonBrief(query, searchResults);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing search for: {Query}", query);
            throw;
        }
    }

    private PersonBrief BuildPersonBrief(string query, List<WebSearchResult> searchResults)
    {
        var name = ExtractName(query);
        var allText = string.Join(" ", searchResults.Select(r => r.Snippet + " " + r.Title));
        
        var brief = new PersonBrief
        {
            Name = name,
            Company = ExtractCompany(allText, name),
            CurrentRole = ExtractRole(allText, name)
        };

        var keyThings = new List<string>();
        var sources = new List<SourceItem>();
        
        foreach (var result in searchResults.Take(5))
        {
            if (!string.IsNullOrWhiteSpace(result.Snippet))
            {
                var snippet = result.Snippet.Length > 150 
                    ? result.Snippet.Substring(0, 150) + "..." 
                    : result.Snippet;
                keyThings.Add(snippet);
            }
            
            sources.Add(new SourceItem
            {
                Title = result.Title,
                Url = result.Url
            });
        }

        while (keyThings.Count < 5)
        {
            keyThings.Add("Additional information not available");
        }

        brief.KeyThings = keyThings.Take(5).ToList();
        brief.Sources = sources;
        
        _logger.LogInformation("Built brief with {SourceCount} sources for: {Query}", 
            sources.Count, query);
        
        return brief;
    }

    private string ExtractCompany(string text, string personName)
    {
        var patterns = new[]
        {
            @"(?:CEO|CTO|CFO|COO|founder|co-founder|works? at|employed by)\s+([A-Z][A-Za-z0-9\s&\.]{2,30})",
            @"([A-Z][A-Za-z0-9\s&\.]{2,30})(?:\s+CEO|\s+founder|\s+co-founder)",
            @$"{Regex.Escape(personName)}.*?(?:at|of)\s+([A-Z][A-Za-z0-9\s&\.]{2,30})"
        };

        foreach (var pattern in patterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success && match.Groups.Count > 1)
            {
                var company = match.Groups[1].Value.Trim();
                if (!string.IsNullOrWhiteSpace(company) && company.Length > 2)
                {
                    return CleanExtractedText(company);
                }
            }
        }

        return "Company information not available";
    }

    private string ExtractRole(string text, string personName)
    {
        var patterns = new[]
        {
            @"(?:is|as|serves as|role of|position of|works as)\s+(?:a\s+|an\s+)?([A-Z][A-Za-z\s]{2,50}?)(?:\s+at|\s+for|\s+of|\.|,)",
            @"([A-Z][A-Za-z\s]{2,50}?)\s+at\s+[A-Z]",
            @$"{Regex.Escape(personName)}[,\s]+([A-Z][A-Za-z\s&]{2,50}?)(?:\s+at|\.|,|$)"
        };

        foreach (var pattern in patterns)
        {
            var match = Regex.Match(text, pattern);
            if (match.Success && match.Groups.Count > 1)
            {
                var role = match.Groups[1].Value.Trim();
                if (!string.IsNullOrWhiteSpace(role) && role.Length > 2 && 
                    !role.Contains("http") && !role.Contains("www"))
                {
                    return CleanExtractedText(role);
                }
            }
        }

        return "Role information not available";
    }

    private string CleanExtractedText(string text)
    {
        text = Regex.Replace(text, @"\s{2,}", " ");
        text = text.Trim(' ', ',', '.', '-', '|');
        
        if (text.Length > 60)
        {
            text = text.Substring(0, 60).Trim();
        }
        
        return text;
    }

    private string ExtractName(string query)
    {
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        
        var capitalized = words.Select(w => 
            char.ToUpper(w[0]) + w.Substring(1).ToLower()
        );
        
        return string.Join(' ', capitalized);
    }

    private PersonBrief CreateEmptyBrief(string query)
    {
        return new PersonBrief
        {
            Name = ExtractName(query),
            Company = "N/A",
            CurrentRole = "N/A",
            KeyThings = new List<string>
            {
                "No information found in web search",
                "Try different search terms",
                "Check spelling of the name",
                "Person may not have significant web presence",
                "Try adding additional context (e.g., company, role)"
            },
            PastRoles = new List<string>(),
            Sources = new List<SourceItem>()
        };
    }
}
