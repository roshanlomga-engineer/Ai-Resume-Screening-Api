using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace AiResumeScreeningApi.Services.Interfaces
{
    public interface IJobService
    {
        Task<JobReadDto> CreateJobAsync(JobCreateDto dto, Guid user);
        Task<UsersReadDto> GetUserAsync(Guid user);
        Task<IEnumerable<JobReadDto>> GetAllAsync(); 
        Task<IEnumerable<SkillsReadDto>> GetSearchSkillsAsync(string query);
        Task<ActionResult<SkillsReadDto>> AddSkillsAsync(SkillsCreateDto js_dto);
        Task<string> AddJobSkillsAsync(Guid jobId, IEnumerable<JobSkillsCreateDto> skills);
    }
}
