// ============================================================
// ResumeClientService.cs
// Project: ResumeSharp.Client
//
// Purpose:
// Client-side service that communicates with the Logic API's
// resume endpoints. Handles saving, loading, updating, and
// deleting resumes from the DB.
//
// Usage:
// Injected into Qualifications.razor and Search.razor via DI.
// Registered as Scoped in Program.cs.
// ============================================================

using System.Net.Http.Json;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Client.Services
{
    public class ResumeClientService
    {
        private readonly HttpClient _httpClient;

        public ResumeClientService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LogicApi");
        }

        // Saves a new resume to the DB. Returns the new ResumeID or -1 on failure
        public async Task<int> SaveResumeAsync(Resume resume)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/resume/save", resume);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return int.TryParse(content, out int id) ? id : -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SaveResume error: {ex.Message}");
                return -1;
            }
        }

        // Loads all the resumes from the DB. Returns empty list on failure
        public async Task<List<Resume>> GetResumesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/resume/list");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<List<Resume>>() ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetResumes error: {ex.Message}");
                return new();
            }
        }

        // Gets the current default resume. Returns null if none set or on failure
        public async Task<Resume?> GetDefaultResumeAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/resume/default");
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Resume>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GotDefaultResume error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Updates an exisitng resume's name, skills, and default status.
        /// Returns true on success
        /// </summary>
        public async Task<bool> UpdateResumeAsync(Resume resume)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/resume/{resume.Id}", resume);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateResume error; {ex.Message}");
                return false;
            }
        }

        
        // Sets a resume as the default. Returns true on success.
        public async Task<bool> SetDefaultResumeAsync(int resumeId)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/resume/{resumeId}/default", null);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SetDefaultResume error: {ex.Message}");
                return false;
            }
        }

        // Deletes a resume by ID. Returns true on success.
        public async Task<bool> DeleteResumeAsync(int resumeId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/resume/{resumeId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteResume error: {ex.Message}");
                return false;
            }
        }
    }
}
