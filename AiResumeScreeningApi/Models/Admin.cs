using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AiResumeScreeningApi.Models
{
    public class Admin
    {
    }
    public class Countries
    {
        public int Id { get; set; }
        public string? Country { get; set; } = default!;
    }
    public class States
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public string? State { get; set; } = default!;
        /// <summary>
        /// Below ICollection property will be interpreted as
        /// ICollection<Cities>? Cities: EF sees this as a One-to-Many relationship.
        /// Interpretation: "One State has many Cities."
        /// EF will look for a column named StatesId (or StateId depending on the Cities class name) in your Cities table to act as the foreign key linking back to this State.
        /// </summary>
        public ICollection<Cities> ?Cities { get; set; }
        /// <summary>
        /// Interpretation: "One State has many Jobs."
        /// The "Shadow Property" Issue: Since your Job class (from the previous image) only has an int State, but the class here is named States (plural), EF gets confused.
        /// It sees ICollection < Job > and thinks: "I need to find a foreign key in the Job table named StatesId."
        ///Because your Job class uses the name State(singular), EF ignores it and creates a hidden Shadow Property called StatesId.
        ///This is exactly why you are getting the "Invalid column name" error.
        ///This is resolved using fluent API in DbContext class. we can also do it using data annotation
        /// </summary>
        public ICollection<Job> ?Jobs { get; set; }

    }
    public class Cities
    {
        public int Id { get; set; }
        public int StateId { get; set; }
        public string? City { get; set; } = default!;

        public States ?State { get; set; }// Navigation property used by EF and not stored procedure

        public ICollection<Job> ?Jobs { get; set; }//this is for EF

    }
    public class Departments
    {
        public int Id { get; set; }
        public string? Department { get; set; } = default!;
    }
    public class EmploymentTypes
    {
        public int Id { get; set; }
        public string? TypeName { get; set; } = default!;
    }
    public class Users
    {
        [Key]
        public Guid UserId { get; set; }
        public string? Email { get; set; } = default!;
        public string? DisplayName { get; set; } = default!;
        public string? PasswordHash { get; set; } = default!;
        public bool IsActive { get; set; } = default!;//type is bool coz database column is bit
        public DateTime CreatedUtc { get; set; }
    }
}
