using EmployeesManager.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeesManager.Data;

/// <summary>
/// Контекст базы данных приложения для работы с данными сотрудников.
/// </summary>
public class EmployeeContext : DbContext
{
    /// <summary>
    /// Представляет коллекцию сотрудников в базе данных.
    /// </summary>
    public DbSet<Employee> Employees { get; set; }

    /// <summary>
    /// Настраивает подключение к базе данных SQLite.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=employees.db");
    }
}