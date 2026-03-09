using Microsoft.EntityFrameworkCore;
using AiResumeScreeningApi.Models;
namespace AiResumeScreening.Api.Infrastructure
{
    //Below is C# 12 Primary Constructor syntax. 
    public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
    {
        /// <summary>
        /// why only set
        ///Actually, it's the exact opposite! The syntax => Set<Job>() is a getter-only property. It is not setter.
        ///We don't "Set" tables, EF Core does. We only get
        ///If we included a setter({ get; set; }), we would be opening a door for bugs.
        /// </summary>
        public DbSet<Job> Jobs => Set<Job>();//this tricks the compiler of null warning. modern syntax
        //or
        //public DbSet<Job> Jobs { get; set; } = null!;//this tricks the compiler of null warning
        public DbSet<Applicant> Applicants => Set<Applicant>();
        public DbSet<Resume> Resumes => Set<Resume>();
        public DbSet<AiResult> AiResults => Set<AiResult>();
        /// <summary>
        /// A configuration hook that runs when EF Core is first initializing to define Fluent API configurations 
        /// The "Rules" for how those tables relate to each other
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Resume>()
                .HasOne(r => r.AiResult)
                .WithOne()
                .HasForeignKey<AiResult>(a => a.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
