namespace StudentManagementSystem.Models.Data
{
        public class Teacher
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string Qualification { get; set; }
            public string SubjectSpecialization { get; set; }

            // Navigation property
            public ICollection<Class>? Classes { get; set; }
        }
    }


