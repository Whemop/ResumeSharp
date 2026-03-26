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
