using AiResumeScreeningApi.Models;

namespace AiResumeScreeningApi.Services.Interfaces
{
    public interface IAiMatchingService
    {
        Task<AiResult> ScoreResumeAgainstJobAsync(string resumeText, string jobDescription);
    }
}
