using ResumeMatch.Models;

namespace ResumeMatch.Services
{
    public class JobMatcher
    {
        public List<JobMatch> MatchJobs(ResumeAnalysis analysis, List<JobListing> jobs)
        {
            var matches = new List<JobMatch>();

            foreach (JobListing job in jobs)
            {
                string jobText = (job.Title + " " + job.Description).ToLower();
                var matchedSkills = new List<string>();

                foreach (string skill in analysis.Skills)
                {
                    if (jobText.Contains(skill.ToLower()))
                    {
                        matchedSkills.Add(skill);
                    }
                }

                int score = analysis.Skills.Count > 0
                    ? (int)((double)matchedSkills.Count / analysis.Skills.Count * 100)
                    : 0;

                matches.Add(new JobMatch
                {
                    Job = job,
                    MatchScore = score,
                    MatchedSkills = matchedSkills
                });
            }

            return matches.OrderByDescending(m => m.MatchScore).ToList();
        }
    }
}