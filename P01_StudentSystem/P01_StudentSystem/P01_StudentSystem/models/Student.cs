
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace P01_StudentSystem.Models;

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

    public ICollection<StudentCourse> StudentCourses { get; set; }
        = new List<StudentCourse>();

    public ICollection<Homework> HomeworkSubmissions { get; set; }
        = new List<Homework>();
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

    public ICollection<StudentCourse> StudentCourses { get; set; }
        = new List<StudentCourse>();

    public ICollection<Resource> Resources { get; set; }
        = new List<Resource>();

    public ICollection<Homework> HomeworkSubmissions { get; set; }
        = new List<Homework>();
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
