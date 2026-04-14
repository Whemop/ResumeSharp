// ============================================================
// JSearchProvider.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Implements IJobSearchProvider for the JSearch API, accessed
// via RapidAPI. Handles authentication, URL and query construction,
// HTTP requests, and normalization of JSearch responses into
// the shared Job model.
//
// API Details:
// - Base URL: https://jsearch.p.rapidapi.com/search
// - Auth: RapidAPI key passed as X-RapidAPI-Key header
// - Method: GET
// - Docs: https://rapidapi.com/letscrape-6bRBa3QguO5/api/jsearch
//
// API Key Setup:
// Keys are read from configuration (appsettings.json or User Secrets).
// Required key: ApiKeys:JSearch:ApiKey
// Subscribe to JSearch on RapidAPI to get a key.
//
// Known Quirks:
// - Location is baked into the query string rather than passed
//   as a separate parameter (e.g. "software engineer in New York")
// - JSearch returns the richest job descriptions of the three
//   providers — good for resume matching
// - Salary is returned as decimal min/max fields, nullable
//
// ============================================================


using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using ResumeSharp.Shared.Models;
using Microsoft.Extensions.Configuration;

namespace ResumeSharp.Logic.Providers
{
    internal class JSearchProvider : IJobSearchProvider
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;

        public string ProviderName => "JSearch";
        public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

        public JSearchProvider(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey = config["ApiKeys:JSearch:ApiKey"] ?? string.Empty;
        }

        public async Task<List<Job>> SearchJobsAsync(JobSearchQuery query)
        {
            var _httpClient = _httpClientFactory.CreateClient();

            if (!IsConfigured)
            {
                Console.WriteLine($"[{ProviderName}] Skipping - not configured.");
                return new List<Job>();
            }

            // JSearch expects location baked into the query string, not as a separate parameter
            // e.g. "software engineer C# in New York"
            var rawQuery = query.GetKeywordString();

            if (!string.IsNullOrEmpty(query.Location))
                rawQuery += $" in {query.Location}";

            var keywords = Uri.EscapeDataString(rawQuery);

            var url = $"https://jsearch.p.rapidapi.com/search" +
                      $"?query={keywords}" +
                      $"&num_page=1" +
                      $"&page=1";

            if (query.RemoteOnly)
                url += "&remote_job_only=true";
            
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Add("Accept", "application/json");
                // JSearch requires these two headers for RapidAPI authentication
                request.Headers.Add("X-RapidAPI-Key", _apiKey);
                request.Headers.Add("X-RapidAPI-Host", "jsearch.p.rapidapi.com");

                var httpResponse = await _httpClient.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();

                // Read as raw bytes for consistent handling across providers
                var bytes = await httpResponse.Content.ReadAsByteArrayAsync();
                var json = Encoding.UTF8.GetString(bytes);
                var response = System.Text.Json.JsonSerializer.Deserialize<JSearchResponse>(json);

                // JSearch returns a top-level "data" array, slice it to ResultsPerProvider
                var jobs = response?.Data?
                    .Take(query.ResultsPerProvider)
                    .Select(MapToJob)
                    .ToList() ?? new List<Job>();

                return jobs;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{ProviderName}] Error: {ex.Message}");
                return new List<Job>();
            }
        }

        // Transforms a JSearch-specific result into the shared Job model
        private Job MapToJob(JSearchResult result) => new Job
        {
            Id = result.JobId,
            Title = result.JobTitle,
            Company = result.EmployerName ?? "Unknown",
            Location = $"{result.JobCity}, {result.JobState}",
            Description = result.JobDescription,
            Url = result.JobApplyLink ?? result.JobGoogleLink,
            DatePosted = result.JobPostedAtDatetimeUtc,
            EmploymentType = result.JobEmploymentType,
            Salary = result.JobMinSalary.HasValue
                        ? $"{result.JobMinSalary:C0} - {result.JobMaxSalary:C0}"
                        : null,
            Source = ProviderName
        };

        // --- Raw response models (JSearch-specific, private to this file) ---

        private class JSearchResponse
        {
            [System.Text.Json.Serialization.JsonPropertyName("data")]
            public List<JSearchResult> Data { get; set; }
        }

        private class JSearchResult
        {
            [System.Text.Json.Serialization.JsonPropertyName("job_id")]
            public string JobId { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_title")]
            public string JobTitle { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("employer_name")]
            public string EmployerName { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_city")]
            public string JobCity { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_state")]
            public string JobState { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_description")]
            public string JobDescription { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_apply_link")]
            public string JobApplyLink { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_google_link")]
            public string JobGoogleLink { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_posted_at_datetime_utc")]
            public string JobPostedAtDatetimeUtc { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_employment_type")]
            public string JobEmploymentType { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_min_salary")]
            public decimal? JobMinSalary { get; set; }

            [System.Text.Json.Serialization.JsonPropertyName("job_max_salary")]
            public decimal? JobMaxSalary { get; set; }
        }
    }
}
