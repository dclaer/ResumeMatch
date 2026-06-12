using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeMatch.Models
{
    public class JobMatch
    {
        public JobListing Job { get; set; } = new();
        public int MatchScore { get; set; }
        public List<string> MatchedSkills { get; set; } = new();

    }
}
