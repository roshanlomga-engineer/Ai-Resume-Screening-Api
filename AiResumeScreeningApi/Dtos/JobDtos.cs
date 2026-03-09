namespace AiResumeScreening.Api.Dtos
{
    /// <summary>
    /// Why are we using record which is immutable data. Why dont we use normal class
    /// 
    /// </summary>
    /// <param name="Title"></param>
    /// <param name="Department"></param>
    /// <param name="Description"></param>
    public record JobCreateDto(int Technology, string Title, int Department, string Description);
    public record JobReadDto(int Id, int Technology, string Title, string Department, string Description, DateTime CreatedAt);

}
