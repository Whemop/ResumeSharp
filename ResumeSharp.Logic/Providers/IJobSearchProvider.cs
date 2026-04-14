// ============================================================
// IJobSearchProvider.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Defines the contract that all job search API providers must
// implement. This interface is the foundation of the provider
// pattern used in this project — each API (Adzuna, JSearch,
// Jooble) has its own provider class that implements this
// interface, allowing them to be used interchangeably by
// JobSearchService.
//
// How to add a new provider:
// 1. Create a new class in the Providers folder that implements
//    this interface (e.g. IndeedProvider.cs)
// 2. Implement ProviderName, IsConfigured, and SearchJobsAsync
// 3. Add the API key to appsettings.json and secrets.json
// 4. Register the provider in Program.cs:
//    builder.Services.AddScoped<IJobSearchProvider, YourProvider>();
// JobSearchService will automatically pick it up from there.
//
// Notes:
// - All providers normalize their API responses into the shared
//   Job model so the rest of the app doesn't need to know which
//   API a result came from
// - IsConfigured allows providers to be gracefully skipped at
//   runtime if their API key is missing rather than crashing
// ============================================================


using ResumeSharp.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeSharp.Logic.Providers
{
    public interface IJobSearchProvider
    {
        // A friendly name for the provider, used for logging and the Job.Source field
        string ProviderName { get; }

        // Returns true if the provider is properly configured (e.g. API key is present)
        bool IsConfigured { get; }

        // The main search method — takes a query, returns a normalized list of jobs
        Task<List<Job>> SearchJobsAsync(JobSearchQuery query);
    }
}
