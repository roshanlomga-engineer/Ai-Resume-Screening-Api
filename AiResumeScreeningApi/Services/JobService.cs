using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Repositories.Interfaces;
using AutoMapper;

namespace AiResumeScreeningApi.Services
{
    /// <summary>
    /// AutoMapper is form AutoMapper.Extensions.Microsoft.DependencyInjection
    ///  package is a bridge that integrates the AutoMapper library into the standard ASP.NET Core Dependency Injection (DI) container
    ///  Why even we need it. Cant we do without it?
    ///  
    /// </summary>
    /// <param name="repo"></param>
    /// <param name="mapper"></param>
    public class JobService(IJobRepository repo, IMapper mapper) : Interfaces.IJobService
    {
        public async Task<JobReadDto> CreateAsync(JobCreateDto dto)
        {
            var entity = new Job { Title = dto.Title, Department = dto.Department, Description = dto.Description };
            entity = await repo.AddAsync(entity);
            return mapper.Map<JobReadDto>(entity);
        }

        public async Task<IEnumerable<JobReadDto>> GetAllAsync()
        {
            var jobs = await repo.GetAllAsync();
            return jobs.Select(j => mapper.Map<JobReadDto>(j));
        }

    }
}
