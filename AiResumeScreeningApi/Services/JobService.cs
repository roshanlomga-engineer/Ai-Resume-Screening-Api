using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Repositories.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AiResumeScreeningApi.Services
{
    /// <summary>
    /// AutoMapper is from AutoMapper.Extensions.Microsoft.DependencyInjection
    ///  package is a bridge that integrates the AutoMapper library into the standard ASP.NET Core Dependency Injection (DI) container
    ///  Why even we need it. Cant we do without it?
    ///  
    /// </summary>
    /// <param name="repo"></param>
    /// <param name="mapper"></param>
    public class JobService(IJobRepository repo, IMapper mapper) : Interfaces.IJobService
    {
        public async Task<UsersReadDto> GetUserAsync(Guid user)
        {
            var users = await repo.GetUser(user);
            return mapper.Map<UsersReadDto>(users);//Map single record
        }
        public async Task<JobReadDto> CreateJobAsync(JobCreateDto dto, Guid user)
        {
            var entity = new Job { Title = dto.Title, Department = dto.Department, City=dto.City,
                State=dto.State,EmploymentType=dto.EmploymentType,MinExperienceYrs=dto.MinExperienceYrs,
                MaxExperienceYrs=dto.MaxExperienceYrs,Description = dto.Description,PostedByUserId=user,
            CreatedUtc=DateTime.UtcNow};

            entity = await repo.AddJobAsync(entity);
            return mapper.Map<JobReadDto>(entity);
        }
        public async Task<string> AddJobSkillsAsync(Guid jobId, IEnumerable<JobSkillsCreateDto> skills)
        {
            try
            {
                foreach (var skill in skills)
                {
                    var entity = new JobSkills
                    {
                        JobId = jobId,
                        SkillId = skill.SkillId,
                        Importance = skill.Importance,
                        IsRequired = skill.IsRequired
                    };
                    await repo.AddJobSkillsAsync(entity);
                }
                return "Job skills added successfully.";
            }
            catch (Exception ex)
            {
                return $"Error adding job skills: {ex.Message}";
            }

        }        
        public async Task<IEnumerable<JobReadDto>> GetAllAsync()
        {
            var jobs = await repo.GetAllAsync();
            return jobs.Select(j => mapper.Map<JobReadDto>(j));//map a list of record
        }
        public async Task<IEnumerable<SkillsReadDto>> GetSearchSkillsAsync(string query)
        {
            var jobs = await repo.GetSearchSkillsAsync(query);
            return jobs.Select(j => mapper.Map<SkillsReadDto>(j));
        }

        public async Task<ActionResult<SkillsReadDto>> AddSkillsAsync(SkillsCreateDto dto)
        {
            var skills = new Skills { Name = dto.Name, Category = dto.Category };
            var skill = await repo.AddSkillsAsync(skills);
            return mapper.Map<SkillsReadDto>(skill);
        }
    }
}
