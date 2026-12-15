namespace Project.Models;

public class Employee
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public ICollection<EmployeeProject> EmployeeProjects { get; set; }
        = new List<EmployeeProject>();
}