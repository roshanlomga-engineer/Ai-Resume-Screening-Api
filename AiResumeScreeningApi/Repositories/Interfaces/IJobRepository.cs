using AiResumeScreeningApi.Models;

namespace AiResumeScreeningApi.Repositories.Interfaces
{
    public interface IJobRepository
    {
        Task<Job> AddAsync(Job job);
        Task<Job?> GetAsync(int id);
        Task<List<Job>> GetAllAsync();

    }
}
