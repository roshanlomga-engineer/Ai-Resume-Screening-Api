namespace AiResumeScreeningApi.Models
{
    public class Resume
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public Job Job { get; set; } = default!;
        public int ApplicantId { get; set; }
        public Applicant Applicant { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public string FilePath { get; set; } = default!; // store path or blob URL
        public string ExtractedText { get; set; } = string.Empty; // optional, for pre-parsed content
        public AiResult? AiResult { get; set; }

    }
}
