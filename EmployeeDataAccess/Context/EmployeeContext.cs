using Microsoft.EntityFrameworkCore;
using EmployeeDataAccess.Model;

namespace EmployeeDataAccess.Context;

public class EmployeeContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().ToTable("Employee");
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, Name = "Olsen", YearsEmployed = 15 },
            new Employee { Id = 2, Name = "Hansen", YearsEmployed = 4 },
            new Employee { Id = 3, Name = "Jensen", YearsEmployed = 9 }
        );
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Employees;User Id=sa;Password=reallyStrongPwd123;TrustServerCertificate=True;");
    }
}