using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Data;
using P01_StudentSystem.Models;

namespace P01_StudentSystem;

public class Program
{
    static void Main(string[] args)
    {
        using var context = new StudentSystemContext();

        context.Database.Migrate();

        SeedData.Seed(context);

        // Display Students
        Console.WriteLine("========== Students ==========");

        var students = context.Students.ToList();

        foreach (var student in students)
        {
            Console.WriteLine(
                $"{student.StudentId} , {student.Name} , {student.PhoneNumber}");
        }

        // Display Courses
        Console.WriteLine("\n========== Courses ==========");

        var courses = context.Courses.ToList();

        foreach (var course in courses)
        {
            Console.WriteLine(
                $"{course.CourseId} , {course.Name} , {course.Price}");
        }

        // Display Resources
        Console.WriteLine("\n========== Resources ==========");

        var resources = context.Resources
            .Include(r => r.Course)
            .ToList();

        foreach (var resource in resources)
        {
            Console.WriteLine(
                $"{resource.ResourceId} , {resource.Name} , {resource.ResourceType} , {resource.Course.Name}");
        }

        // Display Homework
        Console.WriteLine("\n========== Homework ==========");

        var homework = context.HomeworkSubmissions
            .Include(h => h.Student)
            .Include(h => h.Course)
            .ToList();

        foreach (var item in homework)
        {
            Console.WriteLine(
                $"{item.HomeworkId} , {item.Content} , {item.ContentType} , {item.Student.Name} , {item.Course.Name}");
        }

        // Display Student Courses
        Console.WriteLine("\n========== Student Courses ==========");

        var enrollments = context.StudentCourses
            .Include(sc => sc.Student)
            .Include(sc => sc.Course)
            .ToList();

        foreach (var enrollment in enrollments)
        {
            Console.WriteLine(
                $"{enrollment.Student.Name} , {enrollment.Course.Name}");
        }

        // Add New Student
        Console.WriteLine("\n========== Add New Student ==========");

        Console.Write("Enter Student Name: ");
        string studentName = Console.ReadLine() ?? "";

        Console.Write("Enter Phone Number: ");
        string phoneNumber = Console.ReadLine() ?? "";

        Console.Write("Enter Birthday (yyyy-MM-dd) or leave empty: ");
        string birthdayInput = Console.ReadLine() ?? "";

        DateTime? birthday = string.IsNullOrWhiteSpace(birthdayInput)
            ? null
            : DateTime.Parse(birthdayInput);

        var newStudent = new Student
        {
            Name = studentName,
            PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber)
                ? null
                : phoneNumber,
            Birthday = birthday,
            RegisteredOn = DateTime.Now
        };

        context.Students.Add(newStudent);
        context.SaveChanges();

        // Add New Course
        Console.WriteLine("\n========== Add New Course ==========");

        Console.Write("Enter Course Name: ");
        string courseName = Console.ReadLine() ?? "";

        Console.Write("Enter Course Description: ");
        string description = Console.ReadLine() ?? "";

        Console.Write("Enter Course Price: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter Start Date (yyyy-MM-dd): ");
        DateTime startDate = DateTime.Parse(Console.ReadLine() ?? "");

        Console.Write("Enter End Date (yyyy-MM-dd): ");
        DateTime endDate = DateTime.Parse(Console.ReadLine() ?? "");

        var newCourse = new Course
        {
            Name = courseName,
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description,
            Price = price,
            StartDate = startDate,
            EndDate = endDate
        };

        context.Courses.Add(newCourse);
        context.SaveChanges();

        // Enroll Student in Course
        var studentCourse = new StudentCourse
        {
            StudentId = newStudent.StudentId,
            CourseId = newCourse.CourseId
        };

        context.StudentCourses.Add(studentCourse);
        context.SaveChanges();

        Console.WriteLine("\nStudent and Course Saved Successfully!");
    }
}