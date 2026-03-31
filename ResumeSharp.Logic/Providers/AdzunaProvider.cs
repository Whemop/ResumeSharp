using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Net.Http.Json;
using ResumeSharp.Shared.Models;
using Microsoft.Extensions.Configuration;

namespace ResumeSharp.Logic.Providers
{
    public class AdzunaProvider : IJobSearchProvider
    {
        // Store Adzuna Credentials
        private readonly IHttpClientFactory _httpClientFactory; 
        private readonly string _appId;
        private readonly string _appKey;

        public string ProviderName => "Adzuna";
        public bool IsConfigured => !string.IsNullOrEmpty(_appId) && !string.IsNullOrEmpty(_appKey);

        public AdzunaProvider(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory; // Save HttpClient
            _appId = config["ApiKeys:Adzuna:AppId"] ?? string.Empty; // Read API keys from JSON
            _appKey = config["ApiKeys:Adzuna:AppKey"] ?? string.Empty;
        }

        public async Task<List<Job>> SearchJobsAsync(JobSearchQuery query)
        {
            var _httpClient = _httpClientFactory.CreateClient();

            // Runs if API keys are missing
            if(!IsConfigured)
            {
                Console.WriteLine($"[{ProviderName}] Skipping - not configured.");
                return new List<Job>();
            }

            // Adzuna requires country code in the URL - defaulting to "us"
            var country = "us";
            var keywords = Uri.EscapeDataString(query.GetKeywordString()); // Changes url to acceptable format Ex. C# developer remote -> C#%23%20developer%20remote
            // Build out the url and have conditional checks for location or remote work
            var url = $"https://api.adzuna.com/v1/api/jobs/{country}/search/1" + 
                      $"?app_id={_appId}" +
                      $"&app_key={_appKey}" +
                      $"&results_per_page={query.ResultsPerProvider}" +
                      $"&what={keywords}";

            if (!string.IsNullOrEmpty(query.Location))
                url += $"&where={Uri.EscapeDataString(query.Location)}";

            if (query.RemoteOnly)
                url += "&title_only=remote";

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Accept", "application/json");

                var httpResponse = await _httpClient.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();

                // Read as raw bytes to bypass the invalid content-type header Adzuna sends
                var bytes = await httpResponse.Content.ReadAsByteArrayAsync();
                var json = Encoding.UTF8.GetString(bytes);
                var response = System.Text.Json.JsonSerializer.Deserialize<AdzunaResponse>(json);

                return response?.Results?.Select(MapToJob).ToList() ?? new List<Job>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ProviderName}] Error: {ex.Message}");
                return new List<Job>();
            }
        }

        // Transfrom external API format into internal app format
        private Job MapToJob(AdzunaResult result) => new Job
        {
            Id = result.Id,
            Title = result.Title,
            Company = result.Company?.DisplayName ?? "Unknown",
            Location = result.Location?.DisplayName ?? "Unknown",
            Description = result.Description,
            Url = result.RedirectUrl,
            DatePosted = result.Created,
            Salary = result.SalaryMin.HasValue
                        ? $"{result.SalaryMin:C0} - {result.SalaryMax:C0}" // Currency formatting
                        : null,
            Source = ProviderName
        };

        // --- Raw response models (Adzuna-specific, private to this file) ---

        private class AdzunaResponse
        {
            [System.Text.Json.Serialization.JsonPropertyName("results")]
            public List<AdzunaResult> Results { get; set; }
        }

        private class AdzunaResult
        {
            [System.Text.Json.Serialization.JsonPropertyName("id")]
            public string Id { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("title")]
            public string Title { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("company")]
            public AdzunaCompany Company { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("location")]
            public AdzunaLocation Location { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("description")]
            public string Description { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("redirect_url")]
            public string RedirectUrl { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("created")]
            public string Created {  get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("salary_min")]
            public decimal? SalaryMin { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("salary_max")]
            public decimal? SalaryMax {  get; set; }
        }

        private class AdzunaCompany
        {
            [System.Text.Json.Serialization.JsonPropertyName("display_name")]
            public string DisplayName { get; set; }
        }

        private class AdzunaLocation
        {
            [System.Text.Json.Serialization.JsonPropertyName("display_name")]
            public string DisplayName { get; set; }
        }
    }
}
