namespace PersonaBrief.Models;

public class PersonBrief
{
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string CurrentRole { get; set; } = string.Empty;
    
    public List<string> KeyThings { get; set; } = new();
    public List<string> PastRoles { get; set; } = new();
    public List<SourceItem> Sources { get; set; } = new();
}
