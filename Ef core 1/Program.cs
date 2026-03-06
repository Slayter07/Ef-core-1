using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstExample
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new UniversityContext())
            {
                db.Database.EnsureCreated();
                Console.WriteLine("Database created");
            }
        }
    }

    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Enrollment> Enrollments { get; set; }
    }

    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Course> Courses { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public List<Enrollment> Enrollments { get; set; }
    }

    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }

    public class UniversityContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=UniversityDB;Trusted_Connection=True;");
        }
    }
}