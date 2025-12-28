namespace StudentManagementSystem.Models.Data
{
        public class Attendance
        {
            public int Id { get; set; }
            public DateTime Date { get; set; }
            public bool IsPresent { get; set; }

            // Foreign Key to Student
            public int StudentId { get; set; }
            public Student Student { get; set; }  // Navigation property

            // Foreign Key to Class (Optional, depending on your design)
            public int ClassId { get; set; }
            public Class Class { get; set; }  // Navigation property
        }
    }


