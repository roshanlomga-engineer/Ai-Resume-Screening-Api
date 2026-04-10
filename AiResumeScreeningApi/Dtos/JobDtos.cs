namespace AiResumeScreening.Api.Dtos
{
    /// <summary>
    /// Why are we using record which is immutable data. Why dont we use normal class
    /// 
    /// </summary>
    /// <param name="Title"></param>
    /// <param name="Department"></param>
    /// <param name="Description"></param>
    //public record JobCreateDto(int Technology, string Title, int Department, string Description);
    //public record JobReadDto(int Id, int Technology, string Title, int Department, string Description, DateTime CreatedAt);


    // Using classes instead of records to allow for mutable properties and parameterless constructors, which are often required by serializers and ORMs.
    public class JobCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public int Department { get; set; }
        public int City { get; set; }
        public int State { get; set; }
        public int EmploymentType { get; set; }
        public int MinExperienceYrs { get; set; }
        public int MaxExperienceYrs { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid PostedByUserId { get; set; } 
        public int IsActive { get; set; }
        public DateTime CreatedUtc { get; set; }
        public DateTime UpdatedUtc { get; set; }

        // Parameterless constructor for serializers
        public JobCreateDto() { }

        // Parameterized constructor to mirror the record’s positional constructor
        public JobCreateDto(string title, int department, int city, int state, int employmenttype,
            int minexperienceyrs, int maxexperienceyrs, string description)
        {
            Title = title;
            Department = department;
            City = city;
            State = state;
            EmploymentType = employmenttype;
            MinExperienceYrs = minexperienceyrs;
            MaxExperienceYrs= maxexperienceyrs;
            PostedByUserId = new Guid();
            IsActive = 1;
            Description= description;
        }
    }

    //public class JobReadDto
    //{
    //    public int Id { get; set; }
    //    public int Technology { get; set; }
    //    public string Title { get; set; } = string.Empty;
    //    public int Department { get; set; }
    //    public string Description { get; set; } = string.Empty;
    //    public DateTime CreatedAt { get; set; }

    //    // Parameterless constructor for serializers
    //    public JobReadDto() { }

    //    // Parameterized constructor to mirror the record’s positional constructor
    //    public JobReadDto(int id, int technology, string title, int department, string description, DateTime createdAt)
    //    {
    //        Id = id;
    //        Technology = technology;
    //        Title = title;
    //        Department = department;
    //        Description = description;
    //        CreatedAt = createdAt;
    //    }
    //}
    public class JobReadDto
    {
        public Guid JobId { get; set; }
        public string? Title { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Skills { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset? CreatedUtc { get; set; }
        public string? Department { get; set; }
    }
    public class SkillsReadDto
    {
        public int SkillId { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? Normalized { get; set; }
    }
    public class SkillsCreateDto
    {
        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? Normalized { get; set; }
    }
    public class JobSkillsCreateDto
    {
        public int SkillId { get; set; }
        public int Importance { get; set; }
        public bool IsRequired { get; set; }
    }
    public class JobSkillReadDto 
    {
        public Guid JobId { get; set; }
        public int SkillId { get; set; }
        public int Importance { get; set; }
        public bool IsRequired { get; set; }
    }
}
