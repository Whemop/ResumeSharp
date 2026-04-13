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
