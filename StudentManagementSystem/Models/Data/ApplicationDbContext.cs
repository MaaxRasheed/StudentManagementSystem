using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models.Data;

namespace StudentManagementSystem.Models
{
    // Change from DbContext to IdentityDbContext<ApplicationUser>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Your existing DbSets
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Attendance> Attendance { get; set; }
        public DbSet<Mark> Marks { get; set; }

        // ApplicationUsers DbSet is no longer needed as it's handled by IdentityDbContext
        // Remove this line: public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // IMPORTANT: Call base.OnModelCreating first for Identity tables
            base.OnModelCreating(modelBuilder);

            // Set DeleteBehavior to Restrict for all foreign keys to avoid cascading delete paths.
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict); // No cascade delete for Students

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Class)
                .WithMany()
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Restrict); // No cascade delete for Classes

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Class)
                .WithMany()
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict); // No cascade delete for Class in Subject

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Teacher)
                .WithMany()
                .HasForeignKey(s => s.TeacherId)
                .OnDelete(DeleteBehavior.Restrict); // No cascade delete for Teacher in Subject

            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Class)
                .WithMany(c => c.Subjects)
                .HasForeignKey(s => s.ClassId);

            modelBuilder.Entity<Mark>()
                .Property(m => m.MarksObtained)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Mark>()
                .Property(m => m.TotalMarks)
                .HasPrecision(5, 2);
        }
    }
}