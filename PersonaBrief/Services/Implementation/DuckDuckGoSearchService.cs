using HtmlAgilityPack;

namespace PersonaBrief.Services.Implementation;

public class WebSearchResult
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Snippet { get; set; } = string.Empty;
}

public class DuckDuckGoSearchService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DuckDuckGoSearchService> _logger;

    public DuckDuckGoSearchService(HttpClient httpClient, ILogger<DuckDuckGoSearchService> _logger)
    {
        _httpClient = httpClient;
        this._logger = _logger;
    }

    public async Task<List<WebSearchResult>> SearchAsync(string query, int maxResults = 10)
    {
        var results = new List<WebSearchResult>();
        
        try
        {
            var searchUrl = $"https://html.duckduckgo.com/html/?q={Uri.EscapeDataString(query)}";
            _logger.LogInformation("Searching web for: {Query}", query);
            
            var html = await _httpClient.GetStringAsync(searchUrl);
            
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            
            var resultNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'result')]");
            
            if (resultNodes == null)
            {
                _logger.LogWarning("No results found for: {Query}", query);
                return results;
            }
            
            foreach (var node in resultNodes.Take(maxResults))
            {
                var titleNode = node.SelectSingleNode(".//a[@class='result__a']");
                var snippetNode = node.SelectSingleNode(".//a[@class='result__snippet']");
                
                if (titleNode == null) continue;
                
                var result = new WebSearchResult
                {
                    Title = HtmlEntity.DeEntitize(titleNode.InnerText?.Trim() ?? ""),
                    Url = titleNode.GetAttributeValue("href", ""),
                    Snippet = HtmlEntity.DeEntitize(snippetNode?.InnerText?.Trim() ?? "")
                };
                
                if (!string.IsNullOrWhiteSpace(result.Title) && !string.IsNullOrWhiteSpace(result.Url))
                {
                    results.Add(result);
                }
            }
            
            _logger.LogInformation("Found {Count} results for: {Query}", results.Count, query);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching web for: {Query}", query);
        }
        
        return results;
    }
}
