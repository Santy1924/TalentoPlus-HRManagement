using TalentoPlus.Api.Data.Entity.Enums;

namespace TalentoPlus.Api.DTOs
{
    public class EmployeeInfoDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Document { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Position { get; set; } = null!;
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
        public EducationLevel EducationLevel { get; set; }
        public EmployeeStatus Status { get; set; }
        public string DepartmentName { get; set; } = null!;
        public int DepartmentId { get; set; }
    }
}
