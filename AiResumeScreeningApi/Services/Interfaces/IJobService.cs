using AiResumeScreening.Api.Dtos;

namespace AiResumeScreeningApi.Services.Interfaces
{
    public interface IJobService
    {
        Task<JobReadDto> CreateAsync(JobCreateDto dto);
        Task<IEnumerable<JobReadDto>> GetAllAsync();

    }
}
