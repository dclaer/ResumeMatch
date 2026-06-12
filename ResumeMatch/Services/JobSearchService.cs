using System.Text;
using System.Text.Json;
using ResumeMatch.Models;

namespace ResumeMatch.Services
{
    public class JobSearchService
    {
        private readonly string _appId;
        private readonly string _appKey;
        private readonly HttpClient _httpClient;

        public JobSearchService(string appId, string appKey)
        {
            _appId = appId;
            _appKey = appKey;
            _httpClient = new HttpClient();
        }

        public async Task<List<JobListing>> SearchJobsAsync(List<string> skills, string location = "us")
        {
            string keywords = string.Join(" ", skills.Take(3));
            string url = $"https://api.adzuna.com/v1/api/jobs/{location}/search/1" +
                         $"?app_id={_appId}&app_key={_appKey}" +
                         $"&results_per_page=10&what={Uri.EscapeDataString(keywords)}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);
            byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();
            string responseBody = Encoding.UTF8.GetString(responseBytes);

            using JsonDocument doc = JsonDocument.Parse(responseBody);
            var results = doc.RootElement.GetProperty("results");

            var jobs = new List<JobListing>();

            foreach (JsonElement job in results.EnumerateArray())
            {
                jobs.Add(new JobListing
                {
                    Title = job.GetProperty("title").GetString() ?? "",
                    Company = job.TryGetProperty("company", out var company)
                        ? company.GetProperty("display_name").GetString() ?? ""
                        : "Unknown",
                    Description = job.GetProperty("description").GetString() ?? "",
                    Location = job.TryGetProperty("location", out var loc)
                        ? loc.GetProperty("display_name").GetString() ?? ""
                        : "",
                    Url = job.GetProperty("redirect_url").GetString() ?? ""
                });
            }

            return jobs;
        }
    }
}