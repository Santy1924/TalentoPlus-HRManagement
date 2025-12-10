using System;
using TalentoPlus.Web.Data.Entity.Enums;

namespace TalentoPlus.Web.Data.Entity
{
    public class Employee : Person
    {
        public string Position { get; set; } = null!;
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
        public EducationLevel EducationLevel { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // For API authentication
        public string? PasswordHash { get; set; }
    }
}
