namespace AiResumeScreeningApi.Models
{
    public class AiResult
    {
        public int Id { get; set; }
        public int ResumeId { get; set; }
        public Resume Resume { get; set; } = default!;
        public double MatchScore { get; set; }          // 0..100
        public string MatchedSkills { get; set; } = ""; // comma-separated or JSON
        public string MissingSkills { get; set; } = "";
        public string Summary { get; set; } = "";       // short AI summary
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
