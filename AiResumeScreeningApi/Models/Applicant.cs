namespace AiResumeScreeningApi.Models
{
    public class Applicant
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = string.Empty;

    }
}
