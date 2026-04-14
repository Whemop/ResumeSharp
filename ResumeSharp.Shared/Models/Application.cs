using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeSharp.Shared.Models
{
    public class Application
    {
        public int? Id { get; set; }
        public Job Job { get; set; }
        public DateTime Date { get; set; }
        public ApplicationStatus Status { get; set; }
        public Resume Resume { get; set; }
    }

    public enum ApplicationStatus
    {
        Submitted = 0,
        Contacted = 10,
        Interviewing = 20,
        Offered = 30,
        OfferAccepted = 31,
        OfferRejected = 32
    }
}
