using System;
using System.Collections.Generic;

namespace ResumeSharp.Shared.Models
{
    public class Application
    {
        public int? Id { get; set; }
        public Job? Job { get; set; }
        public string? Date { get; set; }
        public string Status { get; set; } = "Saved";
        public string? Notes { get; set; }
        public Resume? Resume { get; set; }
    }
}