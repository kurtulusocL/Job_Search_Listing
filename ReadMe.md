# JobSearch

A Windows Forms application built with .NET that allows you to search for job listings across different countries using the JSearch API via RapidAPI. It also highlights jobs that mention visa sponsorship or relocation support.

## Features

- Search job listings by position and country
- Supports 19 countries
- Highlights jobs with visa sponsorship or relocation support in green
- Direct apply link for each listing

## Getting Started

### Prerequisites

- .NET 6 or higher
- Visual Studio 2022 or higher
- RapidAPI account with JSearch API subscription
  - Get your API key: https://rapidapi.com/letscrape-6bRBa3QguO5/api/jsearch

### Configuration

1. Clone the repository
```bash
git clone https://github.com/yourusername/JobSearch.git
```

2. Open `appsettings.json` and fill in your credentials:

```json
{
  "ApiSettings": {
    "RapidApiKey": "your_rapidapi_key_here",
    "RapidApiHost": "jsearch.p.rapidapi.com",
    "BaseUrl": "https://jsearch.p.rapidapi.com/search"
  }
}
```

3. Build and run the project

## Project Structure

```
JobSearch/
├── Configuration/
│   └── AppSettings.cs        → appsettings.json model
├── Constants/
│   ├── Countries.cs          → country list and country codes
│   ├── ListViewColumns.cs    → column names and widths
│   └── SponsorKeywords.cs    → visa/relocation keywords
├── Helpers/
│   ├── JsonHelper.cs         → JSON parsing helpers
│   └── SponsorChecker.cs     → sponsorship detection
├── Models/
│   └── JobListing.cs         → job listing model
├── Services/
│   └── JobSearchService.cs   → API request and response handling
├── Form1.cs                  → UI
├── Program.cs                → entry point
└── appsettings.json          → configuration
```

## Built With

- .NET Windows Forms
- JSearch API (RapidAPI)
- Microsoft.Extensions.Configuration
- Microsoft.Extensions.Configuration.Json
- Microsoft.Extensions.Configuration.Binder