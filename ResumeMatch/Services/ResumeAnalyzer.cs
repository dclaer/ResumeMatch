using System.Text;
using System.Text.Json;
using ResumeMatch.Models;

namespace ResumeMatch.Services
{
    public class ResumeAnalyzer
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public ResumeAnalyzer(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
        }

        public async Task<ResumeAnalysis> AnalyzeAsync(string resumeText)
        {
            string prompt = $@"
                Analyze this resume and respond ONLY with a JSON object, no markdown, no explanation.
                The JSON must have exactly these fields:
                {{
                    ""skills"": [""skill1"", ""skill2""],
                    ""score"": 7,
                    ""suggestions"": [""suggestion1"", ""suggestion2""],
                    ""summary"": ""brief summary here""
                }}

                Resume:
                {resumeText}
            ";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            string json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

            HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            string responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Gemini Raw Response: " + responseBody); //test

            using JsonDocument doc = JsonDocument.Parse(responseBody);
            string rawText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? "";

            rawText = rawText.Trim();
            if (rawText.StartsWith("```json"))
                rawText = rawText.Substring(7);
            else if (rawText.StartsWith("```"))
                rawText = rawText.Substring(3);

            if (rawText.EndsWith("```"))
                rawText = rawText.Substring(0, rawText.Length - 3);

            rawText = rawText.Trim();

            using JsonDocument resultDoc = JsonDocument.Parse(rawText);
            var root = resultDoc.RootElement;

            var analysis = new ResumeAnalysis
            {
                Score = root.GetProperty("score").GetInt32(),
                Summary = root.GetProperty("summary").GetString() ?? "",
                Skills = root.GetProperty("skills")
                    .EnumerateArray()
                    .Select(s => s.GetString() ?? "")
                    .ToList(),
                Suggestions = root.GetProperty("suggestions")
                    .EnumerateArray()
                    .Select(s => s.GetString() ?? "")
                    .ToList()
            };

            return analysis;
        }
    }
}