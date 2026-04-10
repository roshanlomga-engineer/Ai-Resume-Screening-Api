using System.ComponentModel.DataAnnotations;

namespace AiResumeScreeningApi.Dtos
{
    public class AdminDtos
    {
    }
    /// <summary>
    /// Instead of using one dto common dto object, its recommended to sperate read and create dto for security
    /// Read dto requires a ID property
    /// create dto does'nt requires an ID property, its auto created
    /// </summary>
    public class CountryReadDto
    {
        public int Id { get; set; }
        public string? Country { get; set; } = default!;
    }
    public class StateReadDto
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public string? State { get; set; } = default!;
    }
    public class CityReadDto
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public string? City { get; set; } = default!;
    }
    public class DepartmentReadDto
    {
        public int Id { get; set; }
        public string? Department { get; set; } = default!;
    }
    public class EmploymentTypeReadDto
    {
        public int Id { get; set; }
        public string? TypeName { get; set; } = default!;
    }
    /// <summary>
    /// Below are Create Dtos
    /// we dont need Id property for create, its auto generated
    /// </summary>
    public class CountryCreateDto
    {
        public string? Country { get; set; } = default!;
    }
    public class StateCreateDto
    {
        public int CountryId { get; set; }
        public string? State { get; set; } = default!;
    }
    public class CityCreateDto
    {
        public int StateId { get; set; }
        public string? City { get; set; } = default!;
    }
    public class UsersReadDto
    {
        public Guid UserId { get; set; }
        public string? Email { get; set; } = default!;
        public string? DisplayName { get; set; } = default!;
        public string? PasswordHash { get; set; } = default!;
        public int IsActive { get; set; } = default!;
        public DateTime CreatedUtc { get; set; }
    }
    public class UsersCreateDto
    {
        public string? Email { get; set; } = default!;
        public string? DisplayName { get; set; } = default!;
        public string? PasswordHash { get; set; } = default!;
        public int IsActive { get; set; } = default!;
        public DateTime CreatedUtc { get; set; }
    }
}
