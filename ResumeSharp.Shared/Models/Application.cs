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
        public string Date { get; set; }
        public int Status { get; set; }
        public Resume Resume { get; set; }
    }
}
