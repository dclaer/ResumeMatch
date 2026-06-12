# ResumeMatch — AI Resume Analyzer & Job Matcher

A C# .NET 8 console application that analyzes a resume using Google Gemini AI and matches it against live job listings from the Adzuna API.

## Features
- AI-powered resume analysis using Google Gemini 2.5 Flash
- Extracts skills, scores your resume out of 10, and provides improvement suggestions
- Searches live job listings via the Adzuna API based on your extracted skills
- Scores and ranks each job listing by keyword match percentage

## Tech Stack
- C# / .NET 8
- Google Gemini API (AI analysis)
- Adzuna Jobs API (live job listings)
- HttpClient for HTTP requests
- System.Text.Json for JSON parsing
- Microsoft.Extensions.Configuration for secure config management

## Project Structure
```
ResumeMatch/
├── Config/               # API keys (gitignored)
├── Models/               # Data models
│   ├── ResumeAnalysis.cs
│   ├── JobListing.cs
│   └── JobMatch.cs
├── Services/             # Business logic
│   ├── ResumeAnalyzer.cs
│   ├── JobSearchService.cs
│   └── JobMatcher.cs
└── Program.cs            # Entry point
```
## Setup
1. Clone the repository
2. Create `ResumeMatch/Config/AppSettings.json`:
```json
{
  "Gemini": {
    "ApiKey": "YOUR_GEMINI_KEY"
  },
  "Adzuna": {
    "AppId": "YOUR_APP_ID",
    "AppKey": "YOUR_APP_KEY"
  }
}
```
3. Run the project in Visual Studio 2022 or with `dotnet run`
4. Paste your resume text when prompted, type `END` on a new line when done

## Future Improvements
- Semantic similarity matching using embeddings instead of keyword matching
- Web UI using ASP.NET Core
- Export matched jobs to CSV
- Add weighting for job title match vs description match
