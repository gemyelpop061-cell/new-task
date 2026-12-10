
using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;
using System.Reflection.Emit;

namespace P01_StudentSystem.Data;

public class StudentSystemContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Resource> Resources => Set<Resource>();

    public DbSet<Homework> HomeworkSubmissions => Set<Homework>();

    public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=StudentSystemDB;Trusted_Connection=True;TrustServerCertificate=True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Student - Course many-to-many relationship
        modelBuilder.Entity<StudentCourse>()
            .HasKey(sc => new { sc.StudentId, sc.CourseId });

        modelBuilder.Entity<StudentCourse>()
            .HasOne(sc => sc.Student)
            .WithMany(s => s.StudentCourses)
            .HasForeignKey(sc => sc.StudentId);

        modelBuilder.Entity<StudentCourse>()
            .HasOne(sc => sc.Course)
            .WithMany(c => c.StudentCourses)
            .HasForeignKey(sc => sc.CourseId);

        // Homework - Student relationship
        modelBuilder.Entity<Homework>()
            .HasOne(h => h.Student)
            .WithMany(s => s.HomeworkSubmissions)
            .HasForeignKey(h => h.StudentId);

        // Homework - Course relationship
        modelBuilder.Entity<Homework>()
            .HasOne(h => h.Course)
            .WithMany(c => c.HomeworkSubmissions)
            .HasForeignKey(h => h.CourseId);

        // Resource - Course relationship
        modelBuilder.Entity<Resource>()
            .HasOne(r => r.Course)
            .WithMany(c => c.Resources)
            .HasForeignKey(r => r.CourseId);
    }
}

public static class SeedData
{
    public static void Seed(StudentSystemContext context)
    {
        if (context.Students.Any())
            return;

        var students = new List<Student>
        {
            new Student
            {
                Name = "Ahmed Mohamed",
                PhoneNumber = "0101234567",
                RegisteredOn = DateTime.Now,
                Birthday = new DateTime(2002, 5, 10)
            },
            new Student
            {
                Name = "Omar Ali",
                PhoneNumber = "0111234567",
                RegisteredOn = DateTime.Now,
                Birthday = new DateTime(2001, 8, 15)
            },
            new Student
            {
                Name = "Mona Hassan",
                PhoneNumber = "0121234567",
                RegisteredOn = DateTime.Now
            }
        };

        var courses = new List<Course>
        {
            new Course
            {
                Name = "C#",
                Description = "C# Programming",
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 3, 1),
                Price = 1500
            },
            new Course
            {
                Name = "Entity Framework",
                Description = "EF Core Course",
                StartDate = new DateTime(2026, 2, 1),
                EndDate = new DateTime(2026, 4, 1),
                Price = 2000
            }
        };

        context.Students.AddRange(students);
        context.Courses.AddRange(courses);
        context.SaveChanges();

        var studentCourses = new List<StudentCourse>
        {
            new StudentCourse
            {
                StudentId = students[0].StudentId,
                CourseId = courses[0].CourseId
            },
            new StudentCourse
            {
                StudentId = students[0].StudentId,
                CourseId = courses[1].CourseId
            },
            new StudentCourse
            {
                StudentId = students[1].StudentId,
                CourseId = courses[0].CourseId
            },
            new StudentCourse
            {
                StudentId = students[2].StudentId,
                CourseId = courses[1].CourseId
            }
        };

        var resources = new List<Resource>
        {
            new Resource
            {
                Name = "C# Video",
                Url = "https://example.com/csharp",
                ResourceType = ResourceType.Video,
                CourseId = courses[0].CourseId
            },
            new Resource
            {
                Name = "EF PDF",
                Url = "https://example.com/ef",
                ResourceType = ResourceType.Document,
                CourseId = courses[1].CourseId
            }
        };

        var homework = new List<Homework>
        {
            new Homework
            {
                Content = "homework1.pdf",
                ContentType = ContentType.Pdf,
                SubmissionTime = DateTime.Now,
                StudentId = students[0].StudentId,
                CourseId = courses[0].CourseId
            },
            new Homework
            {
                Content = "homework2.zip",
                ContentType = ContentType.Zip,
                SubmissionTime = DateTime.Now,
                StudentId = students[1].StudentId,
                CourseId = courses[0].CourseId
            },
            new Homework
            {
                Content = "homework3.exe",
                ContentType = ContentType.Application,
                SubmissionTime = DateTime.Now,
                StudentId = students[2].StudentId,
                CourseId = courses[1].CourseId
            }
        };

        context.StudentCourses.AddRange(studentCourses);
        context.Resources.AddRange(resources);
        context.HomeworkSubmissions.AddRange(homework);

        context.SaveChanges();
    }
}
