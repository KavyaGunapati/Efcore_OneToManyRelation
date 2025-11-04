using System;
using Microsoft.EntityFrameworkCore;
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public int CourseId { get; set; } // Foreign Key
    public Course Course { get; set; } = null!; // Navigation Property
}
public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public List<Student> Students { get; set; } = new();
}
public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;");
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("EF Core Code First Project is ready!");
    }
}
