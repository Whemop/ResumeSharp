using System;
using System.Collections.Generic;
using System.Text;
// ============================================================
// JobSearchService.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// The central wrapper service for all job search functionality.
// Orchestrates parallel calls to all registered job API providers,
// aggregates their results, deduplicates jobs that appear across
// multiple providers, and returns a unified JobSearchResult.
//
// This is the single point of contact for job searching —
// controllers and other services should call this rather than
// individual providers directly.
//
// Registered as: Scoped in Program.cs
//
// How it works:
// 1. Filters out unconfigured providers (missing API keys)
// 2. Calls all configured providers simultaneously via Task.WhenAll
// 3. Collects results and per-provider summaries
// 4. Deduplicates jobs by normalized title + company name
// 5. Returns the combined result
//
// Adding a new provider:
// Register it in Program.cs as IJobSearchProvider and it will
// automatically be picked up here — no changes to this file needed.
//
// ============================================================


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
            // All registered IJobSearchProvider implementations are injected here
            // by ASP.NET Core's dependency injection container
            _providers = providers;
        }

        /// <summary>
        /// Runs a job search across all configured providers in parallel,
        /// deduplicates the results, and returns a unified JobSearchResult.
        /// </summary>
        public async Task<JobSearchResult> SearchAsync(JobSearchQuery query)
        {
            var allJobs = new List<Job>();
            var errors = new List<string>();
            var providerSummaries = new List<ProviderSummary>();

            // Build a task for each configured provider and run them all in parallel.
            // Unconfigured providers (missing API keys) are skipped here.
            // Each task catches its own exceptions so one failing provider
            // doesn't prevent the others from returning results.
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

            // Deduplicate jobs that appear across multiple providers.
            // Jobs are considered duplicates if they have the same normalized title and company.
            // The first occurrence (from whichever provider returned it first) is kept.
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

        // Normalizes a string for deduplication comparison by trimming
        // whitespace and converting to lowercase. This ensures that
        // "Software Engineer" and "software engineer" are treated as the same.
        private string Normalize(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Trim().ToLowerInvariant();
        }
    }
}
