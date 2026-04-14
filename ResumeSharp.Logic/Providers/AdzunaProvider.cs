// ============================================================
// AdzunaProvider.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Implements IJobSearchProvider for the Adzuna job search API.
// Handles authentication, URL construction, HTTP requests,
// and normalization of Adzuna's response format into the
// shared Job model.
//
// API Details:
// - Base URL: https://api.adzuna.com/v1/api/jobs/{country}/search/1
// - Auth: App ID and App Key passed as query parameters
// - Method: GET
// - Docs: https://developer.adzuna.com
//
// API Key Setup:
// Keys are read from configuration (appsettings.json or User Secrets).
// Required keys: ApiKeys:Adzuna:AppId and ApiKeys:Adzuna:AppKey
// Register at https://developer.adzuna.com to get credentials.
//
// Known Quirks:
// - Adzuna returns an invalid Content-Type header, so we cannot
//   use GetFromJsonAsync. Instead we read raw bytes and deserialize
//   manually to bypass the content-type validation.
// - Salary is often returned as the same min and max value when
//   only one data point is available — this is expected behavior.
// - Descriptions are truncated snippets, not full job descriptions.
//
// ============================================================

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

        // Only configured if both App ID and App Key are present
        public bool IsConfigured => !string.IsNullOrEmpty(_appId) && !string.IsNullOrEmpty(_appKey);

        public AdzunaProvider(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory; // Save HttpClient
            // Read credentials from appsettings.json or User Secrets
            _appId = config["ApiKeys:Adzuna:AppId"] ?? string.Empty; 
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
            // URL-encode keywords so special characters like C# don't break the request
            var keywords = Uri.EscapeDataString(query.GetKeywordString()); // Changes url to acceptable format Ex. C# developer remote -> C#%23%20developer%20remote
            // Build out the url and have conditional checks for location or remote work
            var url = $"https://api.adzuna.com/v1/api/jobs/{country}/search/1" + 
                      $"?app_id={_appId}" +
                      $"&app_key={_appKey}" +
                      $"&results_per_page={query.ResultsPerProvider}" +
                      $"&what={keywords}";

            // Append optional location filter
            if (!string.IsNullOrEmpty(query.Location))
                url += $"&where={Uri.EscapeDataString(query.Location)}";

            // Filter by remote jobs — appends "remote" to title search
            if (query.RemoteOnly)
                url += "&title_only=remote";

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Accept", "application/json");

                var httpResponse = await _httpClient.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();

                // Read as raw bytes rather than using ReadFromJsonAsync because Adzuna
                // returns a malformed Content-Type header that causes ReadFromJsonAsync
                // to throw. Reading bytes and deserializing manually bypasses this check.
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
            // Format salary range if available — Adzuna often returns same value for min/max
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
