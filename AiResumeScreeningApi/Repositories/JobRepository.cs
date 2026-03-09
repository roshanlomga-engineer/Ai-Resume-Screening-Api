using AiResumeScreening.Api.Infrastructure;
using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AiResumeScreeningApi.Repositories
{
    public class JobRepository(AppDbContext db):IJobRepository
    {
        public async Task<Job> AddAsync(Job job)
        {
            db.Jobs.Add(job);
            await db.SaveChangesAsync();
            return job;
        }

        public Task<Job?> GetAsync(int id) => db.Jobs.FirstOrDefaultAsync(j => j.Id == id);

        public Task<List<Job>> GetAllAsync() => db.Jobs.OrderByDescending(j => j.CreatedAt).ToListAsync();

    }
}
