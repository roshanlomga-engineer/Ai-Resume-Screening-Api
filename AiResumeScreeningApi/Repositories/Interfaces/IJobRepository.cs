using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Models;

namespace AiResumeScreeningApi.Repositories.Interfaces
{
    public interface IJobRepository
    {
        Task<Job> AddJobAsync(Job job); 
        Task AddJobSkillsAsync(JobSkills jobSkill);
        Task<Users> GetUser(Guid user); 
        Task<Job?> GetAsync(Guid id);
        Task<List<JobSpResult>> GetAllAsync();
        Task<List<Skills>> GetSearchSkillsAsync(string query);
        Task<Skills> AddSkillsAsync(Skills skills);

    }
}
