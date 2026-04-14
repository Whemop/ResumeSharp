using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeSharp.Shared.Models
{
    public class Resume
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public List<string> Skills { get; set; }
        public List<string>? Projects { get; set; }
        public List<string>? Awards { get; set; }
        public List<string>? Experiences { get; set; }
        
    }
}
