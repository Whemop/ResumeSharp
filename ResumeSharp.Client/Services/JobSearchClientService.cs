// ============================================================
// JobSearchClientService.cs
// Project: ResumeSharp.Client
//
// Purpose:
// Client-side service that communicates with the Logic API's
// job search endpoint. Acts as the bridge between the Search
// page and the backend job search pipeline (Adzuna, JSearch,
// Jooble).
//
// Usage:
// Injected into Search.razor via dependency injection.
// Registered as Scoped in Program.cs.
//
// Notes:
// - Uses the named "LogicApi" HttpClient configured in Program.cs
// - Returns null on failure so the caller can display an error
//   without crashing
// - The JobSearchQuery and JobSearchResult models are defined in
//   ResumeSharp.Shared so both client and server understand them
//
// ============================================================


using System.Net.Http.Json;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Client.Services
{
    public class JobSearchClientService
    {
        private readonly HttpClient _httpClient;

        public JobSearchClientService(IHttpClientFactory httpClientFactory)
        {
            // Uses the named "LogicApi" client pointing at the Logic API base URL
            _httpClient = httpClientFactory.CreateClient("LogicApi");
        }

        /// <summary>
        /// Sends a job search query to the Logic API and returns aggregated results
        /// from all configured providers. Returns null if the request fails.
        /// </summary>
        public async Task<JobSearchResult?> SearchAsync(JobSearchQuery query)
        {
            try
            {
                // POST the query as JSON to api/jobsearch
                var response = await _httpClient.PostAsJsonAsync("api/jobsearch", query);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<JobSearchResult>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Job search error: {ex.Message}");
                return null;
            }
        }
    }
}
