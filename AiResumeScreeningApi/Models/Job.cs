namespace AiResumeScreeningApi.Models
{
    public class Job
    {
        public int Id { get; set; }
        public int Technology { get; set; }
        public string Title { get; set; } = default!;
        public int Department { get; set; } = default!;
        public string Description { get; set; } = default!;   // JD text
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<Resume> Resumes { get; set; } = new();

    }
}
