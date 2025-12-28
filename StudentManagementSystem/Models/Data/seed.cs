namespace StudentManagementSystem.Models.Data
{
    public class seed
    {
            public static void SeedDatabase(ApplicationDbContext context)
            {
                // Seed Students
                if (!context.Students.Any())
                {
                    context.Students.AddRange(
                        new Student { FullName = "John Doe", DateOfBirth = DateTime.Now.AddYears(-20), Gender = "Male", Email = "john@example.com" },
                        new Student { FullName = "Jane Doe", DateOfBirth = DateTime.Now.AddYears(-22), Gender = "Female", Email = "jane@example.com" }
                    );
                }

                // Seed Teachers
                if (!context.Teachers.Any())
                {
                    context.Teachers.AddRange(
                        new Teacher { FullName = "Mr. Smith", Email = "smith@example.com", Qualification = "M.Sc", SubjectSpecialization = "Math" },
                        new Teacher { FullName = "Ms. Johnson", Email = "johnson@example.com", Qualification = "M.A", SubjectSpecialization = "English" }
                    );
                }

                // Seed other entities as needed

                context.SaveChanges();
            }
        }
    }


