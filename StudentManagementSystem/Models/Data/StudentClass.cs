using System.Security.Claims;

namespace StudentManagementSystem.Models.Data
{
        public class Student
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Gender { get; set; }
            public string Email { get; set; }

            // Foreign Key to Class (if you have one)
            public int ClassId { get; set; }
            public Class Class { get; set; }  // Navigation property
        }
    }


