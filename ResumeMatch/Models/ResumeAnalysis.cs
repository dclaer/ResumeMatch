using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeMatch.Models
{
    public class ResumeAnalysis
    {
        public List<string> Skills { get; set; } = new();
        public int Score { get; set; }
        public List<string> Suggestions { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
    }
}
