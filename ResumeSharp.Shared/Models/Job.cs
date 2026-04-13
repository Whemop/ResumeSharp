using System;
using System.Collections.Generic;
using System.Text;

namespace ResumeSharp.Shared.Models
{
    public class Job
    {
        public string Id { get; set; } // Is it possible to make this an int? - Nathan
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
