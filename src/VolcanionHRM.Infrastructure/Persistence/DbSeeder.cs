using Microsoft.EntityFrameworkCore;
using VolcanionHRM.Domain.Entities;
using VolcanionHRM.Domain.Enums;
using VolcanionHRM.Infrastructure.Persistence;

namespace VolcanionHRM.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if database is already seeded
        if (await context.Users.AnyAsync())
        {
            return; // Database already seeded
        }

        // Create admin user
        var adminUser = new User(
            "admin@volcanionhrm.com",
            BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            "System Administrator",
            UserRole.Admin
        );

        await context.Users.AddAsync(adminUser);

        // Create HR user
        var hrUser = new User(
            "hr@volcanionhrm.com",
            BCrypt.Net.BCrypt.HashPassword("Hr@123"),
            "HR Manager",
            UserRole.HR
        );

        await context.Users.AddAsync(hrUser);

        // Create departments
        var itDepartment = new Department("Information Technology", "IT", "Technology and software development");
        var hrDepartment = new Department("Human Resources", "HR", "Employee management and recruitment");
        var financeDepartment = new Department("Finance", "FIN", "Financial operations and accounting");

        await context.Departments.AddRangeAsync(itDepartment, hrDepartment, financeDepartment);
        await context.SaveChangesAsync();

        // Create sample employee for admin user
        var adminEmployee = new Employee(
            "EMP001",
            adminUser.Id,
            itDepartment.Id,
            "System Administrator",
            DateTime.UtcNow.AddYears(-2)
        );

        adminEmployee.Update(
            itDepartment.Id,
            "System Administrator",
            "123 Main St, Tech City",
            "+1234567890",
            new DateTime(1990, 1, 1)
        );

        await context.Employees.AddAsync(adminEmployee);

        // Create sample employee for HR user
        var hrEmployee = new Employee(
            "EMP002",
            hrUser.Id,
            hrDepartment.Id,
            "HR Manager",
            DateTime.UtcNow.AddYears(-1)
        );

        hrEmployee.Update(
            hrDepartment.Id,
            "HR Manager",
            "456 HR Ave, Business District",
            "+1234567891",
            new DateTime(1985, 6, 15)
        );

        await context.Employees.AddAsync(hrEmployee);

        await context.SaveChangesAsync();
    }
}
