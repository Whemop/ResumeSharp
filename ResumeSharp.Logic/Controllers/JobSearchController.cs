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

        // POST api/jobsearch
        // Accepts a query and returns aggregated jbo results from all providers
        [HttpPost]
        public async Task<ActionResult<JobSearchResult>> Search([FromBody] JobSearchQuery query)
        {
            if (query == null || query.Keywords == null || !query.Keywords.Any())
                return BadRequest("At least one keyword is required.");

            var result = await _jobSearchService.SearchAsync(query);
            return Ok(result);
        }

        // GET api/jobsearch/providers
        // Returns the status of each configured provider - useful for the frontend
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
