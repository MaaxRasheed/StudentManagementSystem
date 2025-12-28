using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return await AdminDashboard();
            }
            else if (User.IsInRole("Teacher"))
            {
                return await TeacherDashboard();
            }
            else if (User.IsInRole("Student"))
            {
                return await StudentDashboard();
            }

            return View("Error");
        }

        private async Task<IActionResult> AdminDashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalStudents = await _context.Students.CountAsync(),
                TotalTeachers = await _context.Teachers.CountAsync(),
                TotalClasses = await _context.Classes.CountAsync(),
                TotalSubjects = await _context.Subjects.CountAsync(),
                RecentStudents = await _context.Students
                    .OrderByDescending(s => s.Id)
                    .Take(5)
                    .ToListAsync(),
                RecentAttendance = await _context.Attendance
                    .Include(a => a.Student)
                    .Include(a => a.Class)
                    .OrderByDescending(a => a.Date)
                    .Take(10)
                    .ToListAsync()
            };

            return View("AdminDashboard", model);
        }

        private async Task<IActionResult> TeacherDashboard()
        {
            var teacherEmail = User.Identity.Name;
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(t => t.Email == teacherEmail);

            if (teacher == null)
            {
                return View("Error");
            }

            var model = new TeacherDashboardViewModel
            {
                Teacher = teacher,
                MyClasses = await _context.Classes
                    .Where(c => c.TeacherId == teacher.Id)
                    .Include(c => c.Students)
                    .ToListAsync(),
                MySubjects = await _context.Subjects
                    .Where(s => s.TeacherId == teacher.Id)
                    .Include(s => s.Class)
                    .ToListAsync(),
                TotalStudents = await _context.Students
                    .Where(s => s.Class.TeacherId == teacher.Id)
                    .CountAsync()
            };

            return View("TeacherDashboard", model);
        }

        private async Task<IActionResult> StudentDashboard()
        {
            var studentEmail = User.Identity.Name;
            var student = await _context.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.Subjects)
                .FirstOrDefaultAsync(s => s.Email == studentEmail);

            if (student == null)
            {
                return View("Error");
            }

            var model = new StudentDashboardViewModel
            {
                Student = student,
                MyMarks = await _context.Marks
                    .Where(m => m.StudentId == student.Id)
                    .Include(m => m.Subject)
                    .ToListAsync(),
                MyAttendance = await _context.Attendance
                    .Where(a => a.StudentId == student.Id)
                    .Include(a => a.Class)
                    .OrderByDescending(a => a.Date)
                    .Take(10)
                    .ToListAsync(),
                AttendancePercentage = CalculateAttendancePercentage(student.Id)
            };

            return View("StudentDashboard", model);
        }

        private decimal CalculateAttendancePercentage(int studentId)
        {
            var totalDays = _context.Attendance.Count(a => a.StudentId == studentId);
            if (totalDays == 0) return 0;

            var presentDays = _context.Attendance.Count(a => a.StudentId == studentId && a.IsPresent);
            return Math.Round((decimal)presentDays / totalDays * 100, 2);
        }
    }
}