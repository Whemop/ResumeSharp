// ============================================================
// JobSearchQuery.cs
// Project: ResumeSharp.Shared
//
// Purpose:
// Represents the search parameters sent from the Blazor client
// to the Logic API when performing a job search. This is the
// input model for the POST api/jobsearch endpoint.
//
// Shared Between:
// - ResumeSharp.Client: Search.razor builds and sends this model
// - ResumeSharp.Logic: JobSearchController receives it,
//   JobSearchService and providers consume it
//
// Notes:
// - Keywords is the primary search driver — populated from
//   manually entered skills or parsed resume skills
// - Most APIs accept a single query string rather than a keyword
//   list, so GetKeywordString() collapses the list for API calls
// - EmploymentType is defined but not currently wired to any
//   provider's API call — available for future implementation
// - ResultsPerProvider controls how many results each individual
//   API returns, not the total. Total can be up to
//   ResultsPerProvider * number of configured providers
//   (minus duplicates removed by deduplication)
//
// ============================================================

using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeSharp.Shared.Models
{
    public class JobSearchQuery
    {
        // Core keyword search — this will be populated from the parsed resume
        public List<string> Keywords { get; set; } = new();

        // Optional filters
        public string? Location { get; set; }        // City, state, or "remote"
        public bool RemoteOnly { get; set; } = false;
        public string? EmploymentType { get; set; }  // e.g. "fulltime", "parttime", "contract"
        public int ResultsPerProvider { get; set; } = 10; // How many results to request per API

        // Convenience method to collapse keywords into a single query string
        // Most APIs want a single search string rather than a list
        public string GetKeywordString() => string.Join(" ", Keywords);
    }
}
