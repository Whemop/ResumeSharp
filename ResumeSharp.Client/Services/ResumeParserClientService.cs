// ============================================================
// ResumeParserClientService.cs
// Project: ResumeSharp.Client
//
// Purpose:
// Client-side service that sends an uploaded resume file to the
// Logic API's resume parsing endpoint and returns the list of
// extracted skills.
//
// Usage:
// Injected into Qualifications.razor via dependency injection.
// Registered as Scoped in Program.cs.
//
// Notes:
// - Uses the named "LogicApi" HttpClient configured in Program.cs
// - Timeout is set to 20 minutes to account for the Python ML
//   model loading time on first use after the API restarts.
//   Subsequent calls in the same session will be much faster.
// - File is sent as multipart/form-data so the Logic API can
//   receive it as an IFormFile
// - Returns an empty list on failure rather than throwing, so
//   the caller can handle it gracefully
//
// ============================================================


using System.Diagnostics.Contracts;
using System.Net.Http.Json;

namespace ResumeSharp.Client.Services
{
    public class ResumeParserClientService
    {
        private readonly HttpClient _httpClient;

        public ResumeParserClientService(IHttpClientFactory httpClientFactory)
        {
            // Uses the named "LogicApi" client pointing at the Logic API base URL
            _httpClient = httpClientFactory.CreateClient("LogicApi");
            // Extended timeout needed because the Python ML models (spaCy and
            // SentenceTransformer) take several minutes to load on first use
            _httpClient.Timeout = TimeSpan.FromMinutes(20); 
        }

        /// <summary>
        /// Polls the Logic API to check whether the Python parser has finished
        /// initializing. Called by pages on load to block interaction until ready.
        /// Returns false on any error so the caller keeps polling.
        /// </summary>
        public async Task<bool> IsParserReadyAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/resume/status");
                if (!response.IsSuccessStatusCode) return false;
                var result = await response.Content.ReadFromJsonAsync<ParserStatus>();
                return result?.IsReady ?? false;
            }
            catch
            {
                // Return false on any error — the caller will retry
                return false;
            }
        }

        /// <summary>
        /// Sends a resume file to the Logic API parser endpoint and returns
        /// a list of extracted skill strings. Returns an empty list on failure.
        /// </summary>
        /// <param name="fileStream">The file stream from the Blazor InputFile component</param>
        /// <param name="fileName">The original file name including extension</param>
        public async Task<List<string>> ParseResumeAsync(Stream fileStream, string fileName)
        {
            try
            {
                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(fileStream);
                content.Add(streamContent, "file", fileName);

                // POST to api/resume/parse on the Logic API
                var response = await _httpClient.PostAsync("api/resume/parse", content);
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Resume parse error: {ex.Message}");
                return new List<string>();
            }
        }

        // Private model for deserializing the parser status response
        private class ParserStatus
        {
            [System.Text.Json.Serialization.JsonPropertyName("isReady")]
            public bool IsReady { get; set; }
        }
    }
}
