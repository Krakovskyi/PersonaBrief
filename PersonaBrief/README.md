# PersonaBrief

Web application for finding information about people using web search.

## Features

- Search by name
- Real-time web search via DuckDuckGo
- Results caching
- Search history autocomplete
- LiteDB storage

## Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or VS Code

## Run

1. Open PersonaBrief.sln
2. Press F5
3. Navigate to https://localhost:7008

## How It Works

Application searches DuckDuckGo and aggregates results. No API keys required.

## Tech Stack

- .NET 8
- Blazor Server
- LiteDB
- HtmlAgilityPack

## Database

LiteDB creates personabrief.db automatically on first run.

## Troubleshooting

### Build errors
```
dotnet clean
dotnet build
```

### No results
Check internet connection. DuckDuckGo may rate limit excessive requests.

### Database issues
Delete personabrief.db and restart.

## License

Demo project.
