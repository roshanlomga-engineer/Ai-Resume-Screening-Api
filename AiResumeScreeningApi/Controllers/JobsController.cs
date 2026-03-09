using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Services;
using AiResumeScreeningApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiResumeScreeningApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController(IJobService jobService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<JobReadDto>> Create(JobCreateDto dto)
        {
            var created = await jobService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobReadDto>>> GetAll()
            => Ok(await jobService.GetAllAsync());

    }
}
