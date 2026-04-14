// ============================================================
// JoobleProvider.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Implements IJobSearchProvider for the Jooble job search API.
// Handles authentication, request construction, HTTP requests,
// and normalization of Jooble responses into the shared Job model.
//
// API Details:
// - Base URL: https://jooble.org/api/{apiKey}
// - Auth: API key embedded directly in the URL path
// - Method: POST with JSON body (unlike Adzuna and JSearch which use GET)
// - Docs: https://jooble.org/api/about
//
// API Key Setup:
// Keys are read from configuration (appsettings.json or User Secrets).
// Required key: ApiKeys:Jooble:ApiKey
// Register at https://jooble.org/api to get a key.
//
// Known Quirks:
// - Jooble uses POST instead of GET, with search parameters in the
//   request body rather than URL query parameters
// - Job IDs are returned as long integers rather than strings
// - Descriptions are returned as HTML snippets and must be stripped
//   of tags before use
// - EmploymentType is often returned as an empty string rather than
//   null — normalized to null in MapToJob
// - Salary is a pre-formatted string rather than numeric min/max fields
//
// ============================================================

using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Text.Json;
using ResumeSharp.Shared.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json.Serialization;

namespace ResumeSharp.Logic.Providers
{
    internal class JoobleProvider : IJobSearchProvider
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;

        public string ProviderName => "Jooble";
        public bool IsConfigured => !string.IsNullOrEmpty(_apiKey);

        public JoobleProvider(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey = config["ApiKeys:Jooble:ApiKey"] ?? string.Empty;
        }

        public async Task<List<Job>> SearchJobsAsync(JobSearchQuery query)
        {
            var _httpClient = _httpClientFactory.CreateClient();

            if (!IsConfigured)
            {
                Console.WriteLine($"[{ProviderName}] Skipping - not configured");
                return new List<Job>();
            }

            // Jooble API key is embedded in the URL path rather than as a header or query param
            var url = $"https://jooble.org/api/{_apiKey}";

            // Jooble uses a POST request with a JSON body instead of URL parameters
            var requestBody = new
            {
                keywords = query.GetKeywordString(),
                location = query.Location ?? string.Empty,
                page = 1
            };

            var requestJson = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("Accept", "application/json");
                request.Content = content;

                var httpResponse = await _httpClient.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();

                // Read as raw bytes for consistent handling across providers
                var bytes = await httpResponse.Content.ReadAsByteArrayAsync();
                var json = Encoding.UTF8.GetString(bytes);
                var response = JsonSerializer.Deserialize<JoobleResponse>(json);

                // Jooble returns all results in a top-level "jobs" array
                // Slice to ResultsPerProvider to keep result counts consistent
                var jobs = response?.Jobs?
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

        // Transforms a Jooble-specific result into the shared Job model
        private Job MapToJob(JoobleResult result) => new Job
        {
            // Jooble returns ID as a long integer — convert to string for the shared model
            Id = result.Id?.ToString(),
            Title = result.Title,
            Company = result.Company,
            Location = result.Location,
            // Strip HTML tags from the description snippet Jooble returns
            Description = StripHtml(result.Snippet),
            Url = result.Link,
            DatePosted = result.Updated,
            EmploymentType = string.IsNullOrEmpty(result.Type) ? null : result.Type,
            Salary = string.IsNullOrEmpty(result.Salary) ? null : result.Salary,
            Source = ProviderName
        };

        // --- Raw response models (Jooble-specific, private to this file) ---

        private class JoobleResponse
        {
            [JsonPropertyName("jobs")]
            public List<JoobleResult> Jobs { get; set; }
        }

        private class JoobleResult
        {
            [JsonPropertyName("id")]
            public long? Id { get; set; }

            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("company")]
            public string Company { get; set; }

            [JsonPropertyName("location")]
            public string Location { get; set; }

            [JsonPropertyName("snippet")]
            public string Snippet { get; set; }

            [JsonPropertyName("salary")]
            public string Salary { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; }

            [JsonPropertyName("link")]
            public string Link { get; set; }

            [JsonPropertyName("updated")]
            public string Updated { get; set; }
        }

        // Removes HTML tags from Jooble description snippets using a regex strip.
        // Jooble returns descriptions with inline <b> tags and other HTML markup.
        private string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", string.Empty).Trim();
           
        }
    }
}
