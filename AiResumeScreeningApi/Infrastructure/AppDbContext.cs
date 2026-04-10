using Microsoft.EntityFrameworkCore;
using AiResumeScreeningApi.Models;
using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;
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
        /// <summary>
        /// Here Set<>() is actually both Get/Set in modern EF.
        /// </summary>
        public DbSet<Applicant> Applicants => Set<Applicant>();
        public DbSet<Resume> Resumes => Set<Resume>();
        public DbSet<AiResult> AiResults => Set<AiResult>();
        public DbSet<Job> Job => Set<Job>();
        public DbSet<JobSpResult> JobSpResult => Set<JobSpResult>();
        public DbSet<Users> Users => Set<Users>();
        public DbSet<Skills> Skills => Set<Skills>();
        public DbSet<JobSkills> JobSkills => Set<JobSkills>();
        public DbSet<Countries> Countries => Set<Countries>();
        public DbSet<States> States => Set<States>();
        public DbSet<Cities> Cities => Set<Cities>();
        public DbSet<Departments> Departments => Set<Departments>();
        public DbSet<EmploymentTypes> EmploymentTypes => Set<EmploymentTypes>();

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
            //modelBuilder.Entity<JobReadDto>().HasNoKey(); // keyless projection
            modelBuilder.Entity<JobSkills>().HasKey(js => new { js.JobId, js.SkillId });//This is required as we dont have a primary key of JobSkills table, instead we have foreign(composite) key. Otherwise it will give compile time error
            modelBuilder.Entity<Job>().HasOne<States>().WithMany(s => s.Jobs).HasForeignKey(j => j.State); // Tells EF 'State' is the FK for 'States'
            modelBuilder.Entity<Job>().HasOne<Cities>().WithMany(s => s.Jobs).HasForeignKey(j => j.City); // Tells EF 'State' is the FK for 'States'
            modelBuilder.Entity<Users>().Property(u => u.UserId).HasColumnType("uniqueidentifier").IsRequired();// this is required because our table userId coulmn has type as 'uniqueidentifier' but we are passing it as GUID
        }

    }
}
