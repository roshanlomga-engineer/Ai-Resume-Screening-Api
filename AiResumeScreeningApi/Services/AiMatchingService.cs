using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Services.Interfaces;

namespace AiResumeScreeningApi.Services
{
    public class AiMatchingService : IAiMatchingService
    {
        public Task<AiResult> ScoreResumeAgainstJobAsync(string resumeText, string jobDescription)
        {
            // TODO: Replace with real provider (Azure OpenAI / OpenAI / ML.NET)
            // Fake baseline scoring just to wire things up
            var random = new Random();
            var score = random.Next(50, 95);

            var result = new AiResult
            {
                MatchScore = score,
                MatchedSkills = "C#, ASP.NET, SQL",
                MissingSkills = "Azure, Docker",
                Summary = "Candidate shows strong .NET and SQL; limited cloud exposure."
            };

            return Task.FromResult(result);
        }
    }
}
