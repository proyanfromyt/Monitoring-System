using MonitoringSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace MonitoringSystem.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // If any Admin exists, do nothing
            if (context.Users.Any(u => u.Role == Role.Admin))
                return;

            // Create default users
            var adminUser = new User
            {
                Username = "admin",
                Password = "admin123",
                Name = "Administrator",
                Email = "admin@example.com",
                Role = Role.Admin
            };

            var studentUser = new User
            {
                Username = "student1",
                Password = "student123",
                Name = "Student One",
                Email = "student1@example.com",
                Role = Role.Student
            };

            var companyUser = new User
            {
                Username = "company1",
                Password = "company123",
                Name = "Company One",
                Email = "company1@example.com",
                Role = Role.Company
            };

            context.Users.AddRange(adminUser, studentUser, companyUser);
            context.SaveChanges();
        }
    }
}
