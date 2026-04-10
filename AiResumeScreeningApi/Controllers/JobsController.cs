using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;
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
        public async Task<Guid> GetUser()
        {
            UsersReadDto user = await jobService.GetUserAsync(Guid.Parse("C8383F14-EE67-4EF9-8D5B-50EA5571B619"));
            return user.UserId;
        }
        [HttpPost]
        public async Task<ActionResult<JobReadDto>> Create(JobCreateDto dto)
        {
            Guid user = await GetUser();
            var created = await jobService.CreateJobAsync(dto, user);
            return CreatedAtAction(nameof(GetAll), new { id = created.JobId }, created);
        }
        //[HttpPost("addJobSkills")]
        //public async Task<ActionResult<string>> AddJobSkills(JobSkillsCreateDto js_dto)
        //{
        //    var added = await jobService.AddJobSkills(js_dto);
        //    return Ok(added);
        //}
        [HttpPost("{jobId:guid}/skills")]
        public async Task<ActionResult<string>> AddJobSkills(
        Guid jobId,
        [FromBody] IEnumerable<JobSkillsCreateDto> skills)
        {
            if (skills == null || !skills.Any())
                return BadRequest("Skills payload is empty.");

            var result = await jobService.AddJobSkillsAsync(jobId, skills);
            return Ok(result); // or Created(...) if you prefer 201 with location header
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<JobReadDto>>> GetAll()
            => Ok(await jobService.GetAllAsync());
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<JobReadDto>>> GetAll()
        //{
        //    return Ok(new List<JobReadDto>

        //    {
        //        // Note the use of ( ) instead of { }
        //        new JobReadDto(1, 1, "Junior Software Engineer", 1, "Develop and maintain software applications.", DateTime.UtcNow),
        //        new JobReadDto(2, 2, "Senior Software Engineer", 2, "Develop and maintain software applications.", DateTime.UtcNow),
        //        new JobReadDto(3, 3, "Junior Software Engineer", 1, "Develop and maintain software applications.", DateTime.UtcNow),
        //        new JobReadDto(4, 3, "Frontend Software Engineer", 3, "Develop and maintain Frontend software applications.", DateTime.UtcNow),
        //        new JobReadDto(5, 1, "Fresher Engineer", 3, "Develop and maintain of new app.", DateTime.UtcNow)
        //    });
        //}
        [HttpGet("Skills")]
        public async Task<ActionResult<IEnumerable<SkillsReadDto>>> GetSearchSkills(string search)
            => Ok(await jobService.GetSearchSkillsAsync(search));
        [HttpPost("Skills")]
        public async Task<ActionResult<SkillsReadDto>> AddSkills([FromBody] SkillsCreateDto skill)
        {            
            var createdSkill=await jobService.AddSkillsAsync(skill);
            return Ok(createdSkill);
            //return CreatedAtAction(nameof(GetSearchSkills), new { search = createdSkill.name }, createdSkill);
        }
    }
}
