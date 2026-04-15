// ============================================================
// SearchSessionService.cs
// Project: ResumeSharp.Client
//
// Purpose:
// Persists active search state and tracked job keys across
// page navigation for the lifetime of the browser session.
// Unlike ResumeSessionService, this is a permanent service
// and does not need to be replaced with DB calls.
//
// Registered as: Singleton in Program.cs
// ============================================================

using ResumeSharp.Shared.Models;

namespace ResumeSharp.Client.Services
{
    public class SearchSessionService
    {
        // The last search result returned by the API
        public JobSearchResult? LastSearchResult { get; private set; }

        // The skills list used in the last search
        public List<string> LastSearchSkills { get; private set; } = new();

        // The location used in the last search
        public string LastSearchLocation { get; private set; } = string.Empty;

        // Whether remote only was checked in the last search
        public bool LastSearchRemoteOnly { get; private set; } = false;

        // Jobs tracked this session — keyed by "Title|Company" to grey out Track buttons
        // This persists for the session but is not saved to the DB
        public HashSet<string> TrackedJobKeys { get; private set; } = new();

        public List<string> LastResumeSkills { get; private set; } = new();

        public void SaveSearchState(JobSearchResult? result, List<string> skills, string location, bool remoteOnly, List<string> resumeSkills)
        {
            LastSearchResult = result;
            LastSearchSkills = new List<string>(skills);
            LastSearchLocation = location;
            LastSearchRemoteOnly = remoteOnly;
            LastResumeSkills = new List<string>(resumeSkills);
        }
        public void AddTrackedJob(string title, string company)
        {
            TrackedJobKeys.Add($"{title}|{company}");
        }

        public void ClearSearchState()
        {
            LastSearchResult = null;
            LastSearchSkills = new();
            LastSearchLocation = string.Empty;
            LastSearchRemoteOnly = false;
        }

        public void RemoveTrackedJob(string title, string company)
        {
            TrackedJobKeys.Remove($"{title}|{company}");
        }
    }
}