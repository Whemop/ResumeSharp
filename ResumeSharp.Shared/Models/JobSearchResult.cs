using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;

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
