using Microsoft.Extensions.Configuration;
using ResumeMatch.Services;

var config = new ConfigurationBuilder()
    .AddJsonFile("Config/AppSettings.json")
    .Build();

string geminiKey = config["Gemini:ApiKey"] ?? throw new Exception("Gemini API key not found");
string adzunaAppId = config["Adzuna:AppId"] ?? throw new Exception("Adzuna App ID not found");
string adzunaAppKey = config["Adzuna:AppKey"] ?? throw new Exception("Adzuna App Key not found");

var analyzer = new ResumeAnalyzer(geminiKey);
var jobSearchService = new JobSearchService(adzunaAppId, adzunaAppKey);
var jobMatcher = new JobMatcher();

Console.WriteLine("=== ResumeMatch AI Resume Analyzer ===\n");
Console.WriteLine("Paste your resume text below. When done, type END on a new line and press Enter:\n");

var lines = new List<string>();
string? line;
while ((line = Console.ReadLine()) != "END")
{
    lines.Add(line ?? "");
}
string resumeText = string.Join("\n", lines);

Console.WriteLine("\nAnalyzing your resume with AI...");
var analysis = await analyzer.AnalyzeAsync(resumeText);

Console.WriteLine($"\nResume Score: {analysis.Score}/10");
Console.WriteLine($"Summary: {analysis.Summary}");
Console.WriteLine("\nExtracted Skills:");
foreach (string skill in analysis.Skills)
    Console.WriteLine($"  - {skill}");

Console.WriteLine("\nSuggestions:");
foreach (string suggestion in analysis.Suggestions)
    Console.WriteLine($"  - {suggestion}");

Console.WriteLine("\nSearching for matching jobs...");
var jobs = await jobSearchService.SearchJobsAsync(analysis.Skills);
var matches = jobMatcher.MatchJobs(analysis, jobs);

Console.WriteLine($"\nTop Job Matches:\n");
foreach (var match in matches)
{
    Console.WriteLine($"  {match.Job.Title} at {match.Job.Company}");
    Console.WriteLine($"  Location: {match.Job.Location}");
    Console.WriteLine($"  Match Score: {match.MatchScore}%");
    Console.WriteLine($"  Matched Skills: {string.Join(", ", match.MatchedSkills)}");
    Console.WriteLine($"  URL: {match.Job.Url}");
    Console.WriteLine();
}