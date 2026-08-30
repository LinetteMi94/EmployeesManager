namespace EmployeesManager.Models;

/// <summary>
/// Представляет сотрудника и содержит его основные персональные данные.
/// </summary>
public class Employee
{
    public int Id { get; init; }
    public string? LastName { get; set; }   
    public string? FirstName { get; set; }  
    public string? MiddleName { get; set; } 
    public DateTime BirthDate { get; set; } 
    public string? Address { get; set; }    
    public string? Department { get; set; } 
    public string? About { get; set; }
    
    public bool IsDeleted { get; set; }
}