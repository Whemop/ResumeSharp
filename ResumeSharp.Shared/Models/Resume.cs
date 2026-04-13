using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeSharp.Shared.Models
{
    public class Resume
    {
        public Contact Owner { get; set; }
        public List<string> Skills { get; set; }
        public List<string>? Projects { get; set; }
        public List<string>? Awards { get; set; }
        public List<JobExperience> Experiences { get; set; }
        public List<Contact>? Contacts { get; set; }
    }
}
