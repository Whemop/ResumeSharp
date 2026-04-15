// ============================================================
// TrackingClientService.cs
// Project: ResumeSharp.Client
//
// Purpose:
// Client-side service that communicates with the Logic API's
// tracking endpoints. Handles saving, loading, updating, and
// removing tracked job applications.
//
// Usage:
// Injected into Search.razor and Tracking.razor via DI.
// Registered as Scoped in Program.cs.
// ============================================================

using System.Net.Http.Json;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Client.Services
{
    public class TrackingClientService
    {
        private readonly HttpClient _httpClient;

        public TrackingClientService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LogicApi");
        }

        /// <summary>
        /// Sends a job to the Logic API to be saved and tracked.
        /// Returns the new ApplicationID or -1 on failure.
        /// </summary>
        public async Task<int> TrackJobAsync(Job job)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/tracking", job);
                response.EnsureSuccessStatusCode();
                // Read as string then parse to avoid silent deserialization failures
                var content = await response.Content.ReadAsStringAsync();
                return int.TryParse(content, out int id) ? id : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TrackJob error: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Loads all tracked applications from the Logic API.
        /// Returns an empty list on failure.
        /// </summary>
        public async Task<List<Application>> GetTrackedJobsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/tracking");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Application>>() ?? new List<Application>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTrackedJobs error: {ex.Message}");
                return new List<Application>();
            }
        }

        /// <summary>
        /// Updates an existing tracked application's status, notes, and job details.
        /// Returns true on success.
        /// </summary>
        public async Task<bool> UpdateApplicationAsync(Application application)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync("api/tracking", application);
                // Treat any 2xx response as success rather than checking deserialized content
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateApplication error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Deletes a tracked application by its ApplicationID.
        /// Returns true on success.
        /// </summary>
        public async Task<bool> DeleteApplicationAsync(int applicationId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/tracking/{applicationId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteApplication error: {ex.Message}");
                return false;
            }
        }
    }
}