namespace Project.Models;

public class Project
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public ICollection<EmployeeProject> EmployeeProjects { get; set; }
        = new List<EmployeeProject>();
}