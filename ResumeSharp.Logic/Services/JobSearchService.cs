using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using ResumeSharp.Shared.Models;
using ResumeSharp.Logic.Providers;
using System.IO.IsolatedStorage;

namespace ResumeSharp.Logic.Services
{
    public class JobSearchService
    {
        private readonly IEnumerable<IJobSearchProvider> _providers;

        public JobSearchService(IEnumerable<IJobSearchProvider> providers)
        {
            _providers = providers;
        }

        public async Task<JobSearchResult> SearchAsync(JobSearchQuery query)
        {
            var allJobs = new List<Job>();
            var errors = new List<string>();
            var providerSummaries = new List<ProviderSummary>();

            // Run all configured providers in parallel
            var tasks = _providers
                .Where(p => p.IsConfigured)
                .Select(async p =>
                {
                    try
                    {
                        var results = await p.SearchJobsAsync(query);
                        return (Provider: p.ProviderName, Jobs: results, Error: (string)null);
                    }
                    catch (Exception ex)
                    {
                        return (Provider: p.ProviderName, Jobs: new List<Job>(), Error: ex.Message);
                    }
                });

            var results = await Task.WhenAll(tasks);

            foreach (var result in results)
            {
                providerSummaries.Add(new ProviderSummary
                {
                    ProviderName = result.Provider,
                    ResultCount = result.Jobs.Count,
                    HadError = result.Error != null,
                    ErrorMessage = result.Error
                });

                allJobs.AddRange(result.Jobs);
            }

            // Deduplicate across provider by matching on title + company
            var deduplicated = allJobs
                .GroupBy(j => $"{Normalize(j.Title)}|{Normalize(j.Company)}")
                .Select(global => global.First())
                .ToList();

            return new JobSearchResult
            {
                Jobs = deduplicated,
                TotalFound = deduplicated.Count,
                ProviderSummaries = providerSummaries,
                Query = query
            };
        }

        // Normalize strings for duplication comparison
        private string Normalize(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Trim().ToLowerInvariant();
        }
    }
}
