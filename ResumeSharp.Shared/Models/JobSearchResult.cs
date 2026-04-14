// ============================================================
// JobSearchResult.cs
// Project: ResumeSharp.Shared
//
// Purpose:
// Represents the complete response returned by the Logic API
// after running a job search. Contains the aggregated and
// deduplicated list of jobs, the original query, and a
// per-provider summary for display in the frontend.
//
// Shared Between:
// - ResumeSharp.Logic: JobSearchService builds and returns this,
//   JobSearchController wraps it in Ok()
// - ResumeSharp.Client: JobSearchClientService deserializes it,
//   Search.razor binds to it for display
//
// Contains Two Classes:
// - JobSearchResult: The top-level response wrapper
// - ProviderSummary: Per-provider result count and error status
//
// Notes:
// - TotalFound reflects the count after deduplication, so it
//   may be less than ResultsPerProvider * number of providers
// - ProviderSummaries allow the frontend to show users which
//   APIs returned results and which had errors
// - HadError on ProviderSummary is true if the provider threw
//   an exception — the search still succeeds with results from
//   the other providers
//
// ============================================================


namespace ResumeSharp.Shared.Models
{
    public class JobSearchResult
    {
        public List<Job> Jobs { get; set; } = new();
        public int TotalFound { get; set; }
        public JobSearchQuery Query { get; set; }
        public List<ProviderSummary> ProviderSummaries { get; set; } = new();
    }

    public class ProviderSummary
    {
        public string ProviderName { get; set; }
        public int ResultCount { get; set; }
        public bool HadError { get; set; }
        public string ErrorMessage { get; set; }
    }
}
