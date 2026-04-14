// ============================================================
// Job.cs
// Project: ResumeSharp.Shared
//
// Purpose:
// The shared data model representing a single job listing.
// This is the normalized format that all job search providers
// map their API-specific responses into, allowing the rest of
// the application to work with a consistent job structure
// regardless of which API it came from.
//
// Shared Between:
// - ResumeSharp.Logic: Providers populate this model in MapToJob
// - ResumeSharp.Client: Search.razor and Tracking.razor display it
//
// Notes:
// - All fields are strings for simplicity and API compatibility.
//   Different APIs return dates, salaries, and IDs in different
//   formats — keeping them as strings avoids conversion issues.
// - Not all fields are populated by all providers. Salary and
//   Description in particular are often null or truncated.
// - Source identifies which API the job came from — useful for
//   display and debugging.
//
// TODO (DB Integration):
// When the DB is implemented, this model will likely need to be
// extended or a separate DB entity created. Consider adding:
// - A DateTracked field for when the user saved the job
// - A UserId field to associate jobs with specific users
// - An ApplicationStatus field for the tracking feature
// The TrackedJob class in Tracking.razor currently handles these
// fields locally — they should eventually move here or to a
// separate shared model once the DB schema is defined.
// ============================================================

using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeSharp.Shared.Models
{
    public class Job
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string DatePosted { get; set; }
        public string EmploymentType { get; set; }  // e.g. Full-time, Part-time, Contract
        public string Salary { get; set; }          // Optional, not all APIs return this
        public string Source { get; set; }           // Which API this came from
    }
}
