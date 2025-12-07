using System;

namespace EmployeeApi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string EducationLevel { get; set; }

        // Property për të llogaritur moshën
        public int Age => DateTime.Now.Year - DateOfBirth.Year;
    }
}