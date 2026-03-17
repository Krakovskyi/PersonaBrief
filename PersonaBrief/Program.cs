using PersonaBrief.Configuration;
using PersonaBrief.Data;
using PersonaBrief.Services.Implementation;
using PersonaBrief.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add LiteDB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Filename=personabrief.db;Connection=shared";

builder.Services.AddSingleton(new LiteDbContext(connectionString));

// Add Configuration
builder.Services.Configure<AISettings>(
    builder.Configuration.GetSection("AI"));

// Add Services
builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IAutocompleteService, AutocompleteService>();
builder.Services.AddHttpClient<DuckDuckGoSearchService>();
builder.Services.AddScoped<IAIService, AIService>();

// Add Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Environment-specific configuration
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// Startup checks
try
{
    var dbContext = app.Services.GetRequiredService<LiteDbContext>();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    
    var cacheCount = dbContext.CacheEntries.Count();
    var historyCount = dbContext.SearchHistory.Count();
    
    logger.LogInformation("Database initialized. Cache: {CacheCount}, History: {HistoryCount}", 
        cacheCount, historyCount);
    logger.LogInformation("Web search: Enabled (DuckDuckGo)");
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "Error during initialization");
}

app.Run();
