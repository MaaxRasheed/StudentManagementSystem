namespace StudentManagementSystem.Models.Data
{
        public class Class
        {
            public int Id { get; set; }  // Primary key
            public string ClassName { get; set; }  // Name of the class, e.g., "Grade 10", "Math 101", etc.

            // Foreign Key to Teacher (each class has a teacher)
            public int TeacherId { get; set; }
            public Teacher Teacher { get; set; }  // Navigation property to Teacher

            // Navigation property for students in the class
            public ICollection<Student>? Students { get; set; }

            // Navigation property for subjects taught in the class
            public ICollection<Subject>? Subjects { get; set; }

        }
    }
