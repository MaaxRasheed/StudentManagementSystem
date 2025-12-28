namespace StudentManagementSystem.Models.Data
{
        public class Mark
        {
            public int Id { get; set; }
            public decimal MarksObtained { get; set; }
            public decimal TotalMarks { get; set; }

            // Foreign Key to Student
            public int StudentId { get; set; }
            public Student Student { get; set; }  // Navigation property

            // Foreign Key to Subject
            public int SubjectId { get; set; }
            public Subject Subject { get; set; }  // Navigation property
        }
    }

