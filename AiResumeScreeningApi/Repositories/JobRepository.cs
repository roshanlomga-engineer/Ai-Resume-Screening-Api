using AiResumeScreening.Api.Dtos;
using AiResumeScreening.Api.Infrastructure;
using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace AiResumeScreeningApi.Repositories
{
    public class JobRepository(AppDbContext db):IJobRepository
    {
        public async Task<Users> GetUser(Guid user)
        {
            return db.Users.FirstOrDefault(u=>u.UserId==user)!;//! is null forgiving operator, avoids warning
        }
        public async Task<Job> AddJobAsync(Job job)
        {
            db.Jobs.Add(job);
            await db.SaveChangesAsync();
            return job;
        }

        public Task<Job?> GetAsync(Guid id) => db.Jobs.FirstOrDefaultAsync(j => j.JobId == id);

        public async Task<List<JobSpResult>> GetAllAsync()
        {
            var list = await db.JobSpResult.FromSqlInterpolated($"EXEC sp_GetAllActiveJobs").ToListAsync();
            return list;
        }
        public async Task<List<Skills>> GetSearchSkillsAsync(string query)
        {
            var list = await db.Skills.FromSqlInterpolated($"select * from Skills where Name like {'%'+query+'%'};").ToListAsync();
            return list;
        }
        public async Task<Skills> AddSkillsAsync(Skills skills)
        {
            db.Skills.Add(skills);
            await db.SaveChangesAsync();
            return skills;
        }
        public async Task AddJobSkillsAsync(JobSkills jobSkill)
        {
            db.JobSkills.Add(jobSkill);
            await db.SaveChangesAsync();
        }
    }
}
