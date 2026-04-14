// ============================================================
// JobSearchController.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// REST API controller that exposes job search functionality
// to the Blazor client. Receives search queries from the client,
// passes them to JobSearchService which aggregates results from
// all configured API providers, and returns the combined results.
//
// Base Route: api/jobsearch
//
// Endpoints:
// - POST api/jobsearch         → Run a job search
// - GET  api/jobsearch/providers → Check provider configuration status
//
// Dependencies:
// - JobSearchService: Orchestrates parallel calls to all providers
//   and handles deduplication
// - IJobSearchProvider: Used by the providers endpoint to report
//   which APIs are configured
//
// Notes:
// - JobSearchService is registered as Scoped in Program.cs
// - Providers are registered as Scoped in Program.cs
//
// ============================================================

using Microsoft.AspNetCore.Mvc;
using ResumeSharp.Shared.Models;
using ResumeSharp.Logic.Services;
using ResumeSharp.Logic.Providers;

namespace ResumeSharp.Logic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobSearchController : ControllerBase
    {
        private readonly JobSearchService _jobSearchService;

        public JobSearchController(JobSearchService jobSearchService)
        {
            _jobSearchService = jobSearchService;
        }

        /// <summary>
        /// POST api/jobsearch
        /// Accepts a JobSearchQuery from the client, runs it against all
        /// configured job API providers in parallel, deduplicates results,
        /// and returns a JobSearchResult containing all jobs and provider summaries.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<JobSearchResult>> Search([FromBody] JobSearchQuery query)
        {
            // Validate that at least one keyword was provided
            if (query == null || query.Keywords == null || !query.Keywords.Any())
                return BadRequest("At least one keyword is required.");

            var result = await _jobSearchService.SearchAsync(query);
            return Ok(result);
        }

        /// <summary>
        /// GET api/jobsearch/providers
        /// Returns the name and configuration status of each registered job
        /// search provider. Useful for displaying API status in the frontend
        /// or for debugging which providers have valid API keys configured.
        /// </summary>
        [HttpGet("providers")]
        public ActionResult<IEnumerable<object>> GetProviderStatus(
            [FromServices] IEnumerable<IJobSearchProvider> providers)
        {
            var status = providers.Select(p => new
            {
                name = p.ProviderName,
                isConfigured = p.IsConfigured
            });

            return Ok(status);
        }
    }
}
