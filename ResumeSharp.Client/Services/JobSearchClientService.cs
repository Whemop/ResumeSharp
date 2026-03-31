using System.Net.Http.Json;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Client.Services
{
    public class JobSearchClientService
    {
        private readonly HttpClient _httpClient;

        public JobSearchClientService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LogicApi");
        }

        public async Task<JobSearchResult?> SearchAsync(JobSearchQuery query)
        {
            try
            {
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
