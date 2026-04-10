using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace AiResumeScreeningApi.Models
{
    [Table("Jobs")]
    public class Job
    {
        public Guid JobId { get; set; }
        public string Title { get; set; } = default!;
        public int Department { get; set; }
        public int City { get; set; }
        //public Cities ?Cities { get; set; } //Navigation property(not recommented). this is used to get the city name when we are using EF and not Stored Procedure
        public int State { get; set; } = 0;
        //public States ?States { get; set; } //Navigation property (not recommented) need not have same name with the column in the db table
        public int EmploymentType { get; set; } = 0;
        public int MinExperienceYrs { get; set; } = 0;
        public int MaxExperienceYrs { get; set; } = 0;
        public string Description { get; set; } = default!;   // JD text
        public Guid PostedByUserId { get; set; }   
        public int IsActive { get; set; } = 1;
        public DateTime CreatedUtc { get; set; } 
        public DateTime UpdatedUtc { get; set; } 

        public List<Resume> Resumes { get; set; } = new();

    }
    /// <summary>
    /// Represents the result of a job stored procedure query without a primary key.
    /// We can use a single above Job Model but EF will complain if we specify any name which is not in the Job table.
    /// And here we have to join different tables to get the result.
    /// we can also use [NotMapped] attribute in the Job model but its not clean and it voilates "Separation of concern"
    /// Note: we are using [Keyless] because if we dont, EF will complain when we add this in the DbSet.
    /// </summary>
    /// <remarks>This class is typically used to map the results of a database stored procedure that does not
    /// return entities with a primary key. It is intended for use with Entity Framework Core's keyless entity
    /// types.</remarks>
    [Keyless]
    public class JobSpResult
    {
        public Guid JobId { get; set; }
        public string ?Title { get; set; }
        public string ?Department { get; set; }
        public string ?City { get; set; }
        public string ?State { get; set; }
        public string ?Country { get; set; }
        public DateTime ?CreatedUtc { get; set; }
        public string ?Skills { get; set; }
        public string ?Description { get; set; }
    }
    public class Skills
    {
        [Key]//Specify this is the key. If the primary key name is Id or SkillsId, EF automatically picks as primary key
        public int SkillId { get; set; }
        public string? Name { get; set; } = default!;
        public string? Category { get; set; } = default!;
        //public string? Normalized { get; set; } = default!;
    }
    public class JobSkills
    {
        public Guid JobId { get; set; }
        public int SkillId { get; set; }
        public int Importance { get; set; }
        public bool IsRequired { get; set; }
    }
}
