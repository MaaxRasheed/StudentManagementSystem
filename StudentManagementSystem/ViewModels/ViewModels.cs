using System.ComponentModel.DataAnnotations;
using StudentManagementSystem.Models.Data;

namespace StudentManagementSystem.ViewModels
{
    // Login ViewModel
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    // Register ViewModel
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Register as")]
        public string Role { get; set; } // Admin, Teacher, Student
    }

    // Admin Dashboard ViewModel
    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalClasses { get; set; }
        public int TotalSubjects { get; set; }
        public List<Student> RecentStudents { get; set; }
        public List<Attendance> RecentAttendance { get; set; }
    }

    // Teacher Dashboard ViewModel
    public class TeacherDashboardViewModel
    {
        public Teacher Teacher { get; set; }
        public List<Class> MyClasses { get; set; }
        public List<Subject> MySubjects { get; set; }
        public int TotalStudents { get; set; }
    }

    // Student Dashboard ViewModel
    public class StudentDashboardViewModel
    {
        public Student Student { get; set; }
        public List<Mark> MyMarks { get; set; }
        public List<Attendance> MyAttendance { get; set; }
        public decimal AttendancePercentage { get; set; }
    }
}