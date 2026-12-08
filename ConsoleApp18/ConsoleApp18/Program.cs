
using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Data;
using P01_StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace P01_StudentSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var context = new StudentSystemContext())
            {
                context.Database.Migrate();

                SeedData.Seed(context);

                var students = context.Students.ToList();

                foreach (var item in students)
                {
                    Console.WriteLine($"{item.StudentId} , {item.Name} , {item.PhoneNumber}");
                }

                Console.WriteLine("////////////////////////////");

                var courses = context.Courses.ToList();

                foreach (var item in courses)
                {
                    Console.WriteLine($"{item.CourseId} , {item.Name} , {item.Price}");
                }

                Console.WriteLine("////////////////////////////");

                var resources = context.Resources
                    .Include(r => r.Course)
                    .ToList();

                foreach (var item in resources)
                {
                    Console.WriteLine($"{item.ResourceId} , {item.Name} , {item.ResourceType} , {item.Course.Name}");
                }

                Console.WriteLine("////////////////////////////");

                var homework = context.HomeworkSubmissions
                    .Include(h => h.Student)
                    .Include(h => h.Course)
                    .ToList();

                foreach (var item in homework)
                {
                    Console.WriteLine($"{item.HomeworkId} , {item.Content} , {item.ContentType} , {item.Student.Name} , {item.Course.Name}");
                }

                Console.WriteLine("////////////////////////////");

                var enrollments = context.StudentCourses
                    .Include(sc => sc.Student)
                    .Include(sc => sc.Course)
                    .ToList();

                foreach (var item in enrollments)
                {
                    Console.WriteLine($"{item.Student.Name} , {item.Course.Name}");
                }

                Console.WriteLine("////////////////////////////");

                Console.WriteLine("Enter Student Name:");
                string studentName = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Phone Number:");
                string phoneNumber = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Birthday (yyyy-MM-dd) or leave empty:");
                string birthdayInput = Console.ReadLine() ?? "";

                DateTime? birthday = string.IsNullOrWhiteSpace(birthdayInput)
                    ? null
                    : DateTime.Parse(birthdayInput);

                var student = new Student
                {
                    Name = studentName,
                    PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber,
                    Birthday = birthday,
                    RegisteredOn = DateTime.Now
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Enter Course Name:");
                string courseName = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Course Description:");
                string description = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Course Price:");
                decimal price = decimal.Parse(Console.ReadLine() ?? "0");

                Console.WriteLine("Enter Start Date (yyyy-MM-dd):");
                DateTime startDate = DateTime.Parse(Console.ReadLine() ?? "");

                Console.WriteLine("Enter End Date (yyyy-MM-dd):");
                DateTime endDate = DateTime.Parse(Console.ReadLine() ?? "");

                var course = new Course
                {
                    Name = courseName,
                    Description = string.IsNullOrWhiteSpace(description) ? null : description,
                    Price = price,
                    StartDate = startDate,
                    EndDate = endDate
                };

                context.Courses.Add(course);
                context.SaveChanges();

                var studentCourse = new StudentCourse
                {
                    StudentId = student.StudentId,
                    CourseId = course.CourseId
                };

                context.StudentCourses.Add(studentCourse);
                context.SaveChanges();

                Console.WriteLine("Student and Course Saved Successfully");
            }
        }
    }
}

namespace P01_StudentSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(10, MinimumLength = 10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }

        public DateTime RegisteredOn { get; set; }

        public DateTime? Birthday { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

        public ICollection<Homework> HomeworkSubmissions { get; set; } = new List<Homework>();
    }

    public class Course
    {
        public int CourseId { get; set; }

        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

        public ICollection<Resource> Resources { get; set; } = new List<Resource>();

        public ICollection<Homework> HomeworkSubmissions { get; set; } = new List<Homework>();
    }

    public class Resource
    {
        public int ResourceId { get; set; }

        public int CourseId { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Unicode(false)]
        public string Url { get; set; } = string.Empty;

        public ResourceType ResourceType { get; set; }

        public Course Course { get; set; } = null!;
    }

    public class Homework
    {
        public int HomeworkId { get; set; }

        [Unicode(false)]
        public string Content { get; set; } = string.Empty;

        public ContentType ContentType { get; set; }

        public DateTime SubmissionTime { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public Student Student { get; set; } = null!;

        public Course Course { get; set; } = null!;
    }

    public class StudentCourse
    {
        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public Student Student { get; set; } = null!;

        public Course Course { get; set; } = null!;
    }

    public enum ResourceType
    {
        Video,
        Presentation,
        Document,
        Other
    }

    public enum ContentType
    {
        Application,
        Pdf,
        Zip
    }
}

namespace P01_StudentSystem.Data
{
    using P01_StudentSystem.Models;
    using System.Reflection.Emit;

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

            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Student)
                .WithMany(s => s.HomeworkSubmissions)
                .HasForeignKey(h => h.StudentId);

            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Course)
                .WithMany(c => c.HomeworkSubmissions)
                .HasForeignKey(h => h.CourseId);

            modelBuilder.Entity<Resource>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Resources)
                .HasForeignKey(r => r.CourseId);

            base.OnModelCreating(modelBuilder);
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
}
