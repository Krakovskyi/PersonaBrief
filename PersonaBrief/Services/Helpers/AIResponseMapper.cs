using System.Text.Json;
using PersonaBrief.Models;

namespace PersonaBrief.Services.Helpers;

public static class AIResponseMapper
{
    public static PersonBrief MapFromJson(string json)
    {
        try
        {
            var rawResponse = JsonSerializer.Deserialize<RawAIResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (rawResponse == null)
            {
                return CreateFallback("Unknown", "Unable to parse AI response");
            }

            return new PersonBrief
            {
                Name = rawResponse.Name ?? "Unknown",
                Company = rawResponse.Company ?? "N/A",
                CurrentRole = rawResponse.CurrentRole ?? "N/A",
                KeyThings = EnsureFiveItems(rawResponse.KeyThings),
                PastRoles = rawResponse.PastRoles ?? new List<string>(),
                Sources = rawResponse.Sources ?? new List<SourceItem>()
            };
        }
        catch
        {
            return CreateFallback("Unknown", "Error parsing AI response");
        }
    }

    private static List<string> EnsureFiveItems(List<string>? items)
    {
        var list = items ?? new List<string>();
        
        while (list.Count < 5)
        {
            list.Add("No additional information");
        }
        
        if (list.Count > 5)
        {
            list = list.Take(5).ToList();
        }
        
        return list;
    }

    private static PersonBrief CreateFallback(string name, string reason)
    {
        return new PersonBrief
        {
            Name = name,
            Company = "N/A",
            CurrentRole = "N/A",
            KeyThings = new List<string>
            {
                reason,
                "Unable to retrieve information",
                "Please try again",
                "Or check API configuration",
                "Contact support if issue persists"
            },
            PastRoles = new List<string>(),
            Sources = new List<SourceItem>()
        };
    }

    private class RawAIResponse
    {
        public string? Name { get; set; }
        public string? Company { get; set; }
        public string? CurrentRole { get; set; }
        public List<string>? KeyThings { get; set; }
        public List<string>? PastRoles { get; set; }
        public List<SourceItem>? Sources { get; set; }
    }
}
