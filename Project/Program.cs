using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

using var context = new AppDbContext();

while (true)
{
    Console.Clear();

    Console.WriteLine("======================================");
    Console.WriteLine(" Employee / Project Management System");
    Console.WriteLine("======================================");
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Display");
    Console.WriteLine("3. Edit");
    Console.WriteLine("4. Delete");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddMenu();
            break;

        case "2":
            DisplayMenu();
            break;

        case "3":
            EditMenu();
            break;

        case "4":
            DeleteMenu();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid choice!");
            Console.ReadLine();
            break;
    }
}


// =====================================================
// ADD MENU
// =====================================================

void AddMenu()
{
    Console.Clear();

    Console.WriteLine("========== ADD ==========");
    Console.WriteLine("1. Add Department");
    Console.WriteLine("2. Add Employee");
    Console.WriteLine("3. Add Project");
    Console.WriteLine("0. Back");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddDepartment();
            break;

        case "2":
            AddEmployee();
            break;

        case "3":
            AddProject();
            break;
    }
}


// =====================================================
// ADD DEPARTMENT
// =====================================================

void AddDepartment()
{
    Console.Clear();

    Console.WriteLine("===== Add Department =====");

    Console.Write("Department Name: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Name cannot be empty.");
        Console.ReadLine();
        return;
    }

    var department = new Department
    {
        Name = name
    };

    context.Departments.Add(department);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Department added successfully!");

    Console.ReadLine();
}


// =====================================================
// ADD EMPLOYEE
// =====================================================

void AddEmployee()
{
    Console.Clear();

    Console.WriteLine("===== Select Department =====");

    var departments = context.Departments
        .OrderBy(d => d.Name)
        .ToList();

    if (departments.Count == 0)
    {
        Console.WriteLine("No departments available.");
        Console.ReadLine();
        return;
    }

    for (int i = 0; i < departments.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {departments[i].Name}");
    }

    Console.WriteLine();
    Console.Write("Choose Department: ");

    if (!int.TryParse(Console.ReadLine(), out int departmentChoice) ||
        departmentChoice < 1 ||
        departmentChoice > departments.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var selectedDepartment = departments[departmentChoice - 1];

    Console.WriteLine();

    Console.Write("First Name: ");
    string? firstName = Console.ReadLine();

    Console.Write("Last Name: ");
    string? lastName = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(firstName) ||
        string.IsNullOrWhiteSpace(lastName))
    {
        Console.WriteLine("Name cannot be empty.");
        Console.ReadLine();
        return;
    }

    var employee = new Employee
    {
        FirstName = firstName,
        LastName = lastName,
        DepartmentId = selectedDepartment.Id
    };

    context.Employees.Add(employee);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Employee added successfully!");

    Console.ReadLine();
}


// =====================================================
// ADD PROJECT
// =====================================================

void AddProject()
{
    Console.Clear();

    Console.WriteLine("===== Add Project =====");

    Console.Write("Project Name: ");
    string? name = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Project name cannot be empty.");
        Console.ReadLine();
        return;
    }

    Console.Write("Start Date (yyyy-MM-dd): ");

    if (!DateTime.TryParse(Console.ReadLine(), out DateTime startDate))
    {
        Console.WriteLine("Invalid date.");
        Console.ReadLine();
        return;
    }

    Console.Write("End Date (yyyy-MM-dd) or leave empty: ");

    string? endDateInput = Console.ReadLine();

    DateTime? endDate = null;

    if (!string.IsNullOrWhiteSpace(endDateInput))
    {
        if (!DateTime.TryParse(endDateInput, out DateTime parsedEndDate))
        {
            Console.WriteLine("Invalid date.");
            Console.ReadLine();
            return;
        }

        endDate = parsedEndDate;
    }

    var project = new Project.Models.Project
    {
        Name = name,
        StartDate = startDate,
        EndDate = endDate
    };

    context.Projects.Add(project);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Project added successfully!");

    Console.ReadLine();
}


// =====================================================
// DISPLAY MENU
// =====================================================

void DisplayMenu()
{
    Console.Clear();

    Console.WriteLine("========== DISPLAY ==========");
    Console.WriteLine("1. Employees");
    Console.WriteLine("2. Departments");
    Console.WriteLine("3. Projects");
    Console.WriteLine("0. Back");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            DisplayEmployees();
            break;

        case "2":
            DisplayDepartments();
            break;

        case "3":
            DisplayProjects();
            break;
    }
}


// =====================================================
// DISPLAY EMPLOYEES
// =====================================================

void DisplayEmployees()
{
   Console.Clear();

    var employees = context.Employees
        .Include(e => e.Department)
        .Include(e => e.EmployeeProjects)
            .ThenInclude(ep => ep.Project)
        .OrderBy(e => e.FirstName)
        .ToList();

    Console.WriteLine("========== EMPLOYEES ==========");

    if (employees.Count == 0)
    {
        Console.WriteLine("No employees available.");
        Console.ReadLine();
        return;
    }

    foreach (var employee in employees)
    {
        Console.WriteLine();
        Console.WriteLine($"Name: {employee.FirstName} {employee.LastName}");
        Console.WriteLine($"Department: {employee.Department?.Name ?? "None"}");

        Console.Write("Projects: ");

        if (employee.EmployeeProjects.Count == 0)
        {
            Console.WriteLine("None");
        }
        else
        {
            Console.WriteLine(
                string.Join(
                    ", ",
                    employee.EmployeeProjects
                        .Select(ep => ep.Project.Name)
                )
            );
        }
    }

    Console.ReadLine();
}


// =====================================================
// DISPLAY DEPARTMENTS
// =====================================================

void DisplayDepartments()
{
    Console.Clear();

    var departments = context.Departments
        .Include(d => d.Employees)
        .OrderBy(d => d.Name)
        .ToList();

    Console.WriteLine("========== DEPARTMENTS ==========");

    if (departments.Count == 0)
    {
        Console.WriteLine("No departments available.");
        Console.ReadLine();
        return;
    }

    foreach (var department in departments)
    {
        Console.WriteLine();
        Console.WriteLine($"Department: {department.Name}");

        if (department.Employees.Count == 0)
        {
            Console.WriteLine("Employees: None");
        }
        else
        {
            Console.WriteLine("Employees:");

            foreach (var employee in department.Employees)
            {
                Console.WriteLine(
                    $"  - {employee.FirstName} {employee.LastName}"
                );
            }
        }
    }

    Console.ReadLine();
}


// =====================================================
// DISPLAY PROJECTS
// =====================================================

void DisplayProjects()
{
    Console.Clear();

    var projects = context.Projects
        .Include(p => p.EmployeeProjects)
            .ThenInclude(ep => ep.Employee)
        .OrderBy(p => p.Name)
        .ToList();

    Console.WriteLine("========== PROJECTS ==========");

    if (projects.Count == 0)
    {
        Console.WriteLine("No projects available.");
        Console.ReadLine();
        return;
    }

    foreach (var project in projects)
    {
        Console.WriteLine();
        Console.WriteLine($"Project: {project.Name}");
        Console.WriteLine($"Start Date: {project.StartDate:yyyy-MM-dd}");

        Console.WriteLine(
            $"End Date: {(project.EndDate.HasValue
                ? project.EndDate.Value.ToString("yyyy-MM-dd")
                : "Not finished")}"
        );

        if (project.EmployeeProjects.Count == 0)
        {
            Console.WriteLine("Employees: None");
        }
        else
        {
            Console.WriteLine("Employees:");

            foreach (var employeeProject in project.EmployeeProjects)
            {
                Console.WriteLine(
                    $"  - {employeeProject.Employee.FirstName} " +
                    $"{employeeProject.Employee.LastName}"
                );
            }
        }
    }

    Console.ReadLine();
}


// =====================================================
// EDIT MENU
// =====================================================

void EditMenu()
{
    Console.Clear();

    Console.WriteLine("========== EDIT ==========");
    Console.WriteLine("1. Edit Employee");
    Console.WriteLine("2. Edit Department");
    Console.WriteLine("3. Edit Project");
    Console.WriteLine("0. Back");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            EditEmployee();
            break;

        case "2":
            EditDepartment();
            break;

        case "3":
            EditProject();
            break;
    }
}


// =====================================================
// EDIT EMPLOYEE
// =====================================================

void EditEmployee()
{
    Console.Clear();

    var employees = context.Employees
        .Include(e => e.Department)
        .OrderBy(e => e.FirstName)
        .ToList();

    if (employees.Count == 0)
    {
        Console.WriteLine("No employees available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== EMPLOYEES ==========");

    for (int i = 0; i < employees.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {employees[i].FirstName} {employees[i].LastName}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Employee: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > employees.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var employee = employees[choice - 1];

    while (true)
    {
        Console.Clear();

        Console.WriteLine("===== Employee =====");
        Console.WriteLine(
            $"Employee: {employee.FirstName} {employee.LastName}"
        );
        Console.WriteLine(
            $"Department: {employee.Department?.Name ?? "None"}"
        );

        Console.WriteLine();
        Console.WriteLine("1. Edit Employee Data");
        Console.WriteLine("2. Change Department");
        Console.WriteLine("3. Assign Project");
        Console.WriteLine("4. Remove Project");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? editChoice = Console.ReadLine();

        switch (editChoice)
        {
            case "1":
                EditEmployeeData(employee);
                break;

            case "2":
                ChangeEmployeeDepartment(employee);
                break;

            case "3":
                AssignProjectToEmployee(employee);
                break;

            case "4":
                RemoveProjectFromEmployee(employee);
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                Console.ReadLine();
                break;
        }
    }
}


// =====================================================
// EDIT EMPLOYEE DATA
// =====================================================

void EditEmployeeData(Employee employee)
{
    Console.Clear();

    Console.WriteLine("===== Current Employee Data =====");
    Console.WriteLine($"First Name: {employee.FirstName}");
    Console.WriteLine($"Last Name: {employee.LastName}");
    Console.WriteLine($"Department: {employee.Department?.Name ?? "None"}");

    Console.WriteLine();

    Console.Write("New First Name (Enter to keep old): ");
    string? firstName = Console.ReadLine();

    Console.Write("New Last Name (Enter to keep old): ");
    string? lastName = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(firstName))
    {
        employee.FirstName = firstName;
    }

    if (!string.IsNullOrWhiteSpace(lastName))
    {
        employee.LastName = lastName;
    }

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Employee data updated successfully!");

    Console.ReadLine();
}


// =====================================================
// CHANGE EMPLOYEE DEPARTMENT
// =====================================================

void ChangeEmployeeDepartment(Employee employee)
{
    Console.Clear();

    Console.WriteLine("===== Current Department =====");
    Console.WriteLine(
        employee.Department?.Name ?? "None"
    );

    Console.WriteLine();
    Console.WriteLine("===== Departments =====");

    var departments = context.Departments
        .OrderBy(d => d.Name)
        .ToList();

    if (departments.Count == 0)
    {
        Console.WriteLine("No departments available.");
        Console.ReadLine();
        return;
    }

    for (int i = 0; i < departments.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {departments[i].Name}");
    }

    Console.WriteLine();
    Console.Write("Choose Department (0 = keep old): ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    if (choice == 0)
    {
        return;
    }

    if (choice < 1 || choice > departments.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    employee.DepartmentId = departments[choice - 1].Id;

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Department updated successfully!");

    Console.ReadLine();
}


// =====================================================
// ASSIGN PROJECT TO EMPLOYEE
// =====================================================

void AssignProjectToEmployee(Employee employee)
{
    Console.Clear();

    var currentProjects = context.EmployeeProjects
        .Where(ep => ep.EmployeeId == employee.Id)
        .Select(ep => ep.ProjectId)
        .ToList();

    var projects = context.Projects
        .Where(p => !currentProjects.Contains(p.Id))
        .OrderBy(p => p.Name)
        .ToList();

    Console.WriteLine(
        $"Employee: {employee.FirstName} {employee.LastName}"
    );

    Console.WriteLine();

    if (projects.Count == 0)
    {
        Console.WriteLine("No available projects to assign.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("===== Available Projects =====");

    for (int i = 0; i < projects.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {projects[i].Name}");
    }

    Console.WriteLine();
    Console.Write("Choose Project (0 = cancel): ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    if (choice == 0)
    {
        return;
    }

    if (choice < 1 || choice > projects.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var selectedProject = projects[choice - 1];

    var employeeProject = new EmployeeProject
    {
        EmployeeId = employee.Id,
        ProjectId = selectedProject.Id
    };

    context.EmployeeProjects.Add(employeeProject);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine(
        $"Project '{selectedProject.Name}' assigned successfully!"
    );

    Console.ReadLine();
}


// =====================================================
// REMOVE PROJECT FROM EMPLOYEE
// =====================================================

void RemoveProjectFromEmployee(Employee employee)
{
    Console.Clear();

    var employeeProjects = context.EmployeeProjects
        .Include(ep => ep.Project)
        .Where(ep => ep.EmployeeId == employee.Id)
        .ToList();

    Console.WriteLine(
        $"Employee: {employee.FirstName} {employee.LastName}"
    );

    Console.WriteLine();

    if (employeeProjects.Count == 0)
    {
        Console.WriteLine("Employee has no projects.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("===== Current Projects =====");

    for (int i = 0; i < employeeProjects.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {employeeProjects[i].Project.Name}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Project to Remove (0 = cancel): ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    if (choice == 0)
    {
        return;
    }

    if (choice < 1 || choice > employeeProjects.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var selectedEmployeeProject = employeeProjects[choice - 1];

    context.EmployeeProjects.Remove(selectedEmployeeProject);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Project removed successfully!");

    Console.ReadLine();
}


// =====================================================
// EDIT DEPARTMENT
// =====================================================

void EditDepartment()
{
    Console.Clear();

    var departments = context.Departments
        .Include(d => d.Employees)
        .OrderBy(d => d.Name)
        .ToList();

    if (departments.Count == 0)
    {
        Console.WriteLine("No departments available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== DEPARTMENTS ==========");

    for (int i = 0; i < departments.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {departments[i].Name}");
    }

    Console.WriteLine();
    Console.Write("Choose Department: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > departments.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var department = departments[choice - 1];

    while (true)
    {
        Console.Clear();

        Console.WriteLine("===== Department =====");
        Console.WriteLine($"Department: {department.Name}");

        Console.WriteLine();
        Console.WriteLine("Employees:");

        if (department.Employees.Count == 0)
        {
            Console.WriteLine("None");
        }
        else
        {
            foreach (var employee in department.Employees)
            {
                Console.WriteLine(
                    $"- {employee.FirstName} {employee.LastName}"
                );
            }
        }

        Console.WriteLine();
        Console.WriteLine("1. Edit Department Data");
        Console.WriteLine("2. Assign Employee");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? editChoice = Console.ReadLine();

        switch (editChoice)
        {
            case "1":
                EditDepartmentData(department);
                break;

            case "2":
                AssignEmployeeToDepartment(department);
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                Console.ReadLine();
                break;
        }
    }
}


// =====================================================
// EDIT DEPARTMENT DATA
// =====================================================

void EditDepartmentData(Department department)
{
    Console.Clear();

    Console.WriteLine("===== Current Department Data =====");
    Console.WriteLine($"Name: {department.Name}");

    Console.WriteLine();
    Console.Write("New Name (Enter to keep old): ");

    string? name = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(name))
    {
        department.Name = name;
    }

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Department updated successfully!");

    Console.ReadLine();
}


// =====================================================
// ASSIGN EMPLOYEE TO DEPARTMENT
// =====================================================

void AssignEmployeeToDepartment(Department department)
{
    Console.Clear();

    Console.WriteLine(
        $"Department: {department.Name}"
    );

    Console.WriteLine();

    var employees = context.Employees
        .Where(e => e.DepartmentId != department.Id)
        .OrderBy(e => e.FirstName)
        .ToList();

    if (employees.Count == 0)
    {
        Console.WriteLine("No employees available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("===== Employees =====");

    for (int i = 0; i < employees.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {employees[i].FirstName} {employees[i].LastName}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Employee (0 = cancel): ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    if (choice == 0)
    {
        return;
    }

    if (choice < 1 || choice > employees.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var employee = employees[choice - 1];

    employee.DepartmentId = department.Id;

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine(
        $"{employee.FirstName} {employee.LastName} " +
        $"assigned to {department.Name}."
    );

    Console.ReadLine();
}


// =====================================================
// EDIT PROJECT
// =====================================================

void EditProject()
{
    Console.Clear();

    var projects = context.Projects
        .OrderBy(p => p.Name)
        .ToList();

    if (projects.Count == 0)
    {
        Console.WriteLine("No projects available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== PROJECTS ==========");

    for (int i = 0; i < projects.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {projects[i].Name}");
    }

    Console.WriteLine();
    Console.Write("Choose Project: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > projects.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var project = projects[choice - 1];

    while (true)
    {
        Console.Clear();

        Console.WriteLine("===== Project =====");
        Console.WriteLine($"Name: {project.Name}");
        Console.WriteLine($"Start Date: {project.StartDate:yyyy-MM-dd}");

        Console.WriteLine(
            $"End Date: {(project.EndDate.HasValue
                ? project.EndDate.Value.ToString("yyyy-MM-dd")
                : "None")}"
        );

        Console.WriteLine();
        Console.WriteLine("1. Edit Project Data");
        Console.WriteLine("2. Assign Employee");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? editChoice = Console.ReadLine();

        switch (editChoice)
        {
            case "1":
                EditProjectData(project);
                break;

            case "2":
                AssignEmployeeToProject(project);
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid choice.");
                Console.ReadLine();
                break;
        }
    }
}


// =====================================================
// EDIT PROJECT DATA
// =====================================================

void EditProjectData(Project.Models.Project project)
{
    Console.Clear();

    Console.WriteLine("===== Current Project Data =====");

    Console.WriteLine($"Name: {project.Name}");
    Console.WriteLine($"Start Date: {project.StartDate:yyyy-MM-dd}");

    Console.WriteLine(
        $"End Date: {(project.EndDate.HasValue
            ? project.EndDate.Value.ToString("yyyy-MM-dd")
            : "None")}"
    );

    Console.WriteLine();

    Console.Write("New Name (Enter to keep old): ");

    string? name = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(name))
    {
        project.Name = name;
    }

    Console.Write("New Start Date (Enter to keep old): ");

    string? startInput = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(startInput) &&
        DateTime.TryParse(startInput, out DateTime startDate))
    {
        project.StartDate = startDate;
    }

    Console.Write(
        "New End Date (Enter to keep old, or type 'null' to remove): "
    );

    string? endInput = Console.ReadLine();

    if (endInput?.ToLower() == "null")
    {
        project.EndDate = null;
    }
    else if (!string.IsNullOrWhiteSpace(endInput) &&
             DateTime.TryParse(endInput, out DateTime endDate))
    {
        project.EndDate = endDate;
    }

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Project updated successfully!");

    Console.ReadLine();
}


// =====================================================
// ASSIGN EMPLOYEE TO PROJECT
// =====================================================

void AssignEmployeeToProject(Project.Models.Project project)
{
    Console.Clear();

    Console.WriteLine($"Project: {project.Name}");
    Console.WriteLine();

    var assignedEmployeeIds = context.EmployeeProjects
        .Where(ep => ep.ProjectId == project.Id)
        .Select(ep => ep.EmployeeId)
        .ToList();

    var employees = context.Employees
        .Where(e => !assignedEmployeeIds.Contains(e.Id))
        .OrderBy(e => e.FirstName)
        .ToList();

    if (employees.Count == 0)
    {
        Console.WriteLine("No available employees to assign.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("===== Available Employees =====");

    for (int i = 0; i < employees.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {employees[i].FirstName} {employees[i].LastName}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Employee (0 = cancel): ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    if (choice == 0)
    {
        return;
    }

    if (choice < 1 || choice > employees.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var employee = employees[choice - 1];

    var employeeProject = new EmployeeProject
    {
        EmployeeId = employee.Id,
        ProjectId = project.Id
    };

    context.EmployeeProjects.Add(employeeProject);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine(
        $"{employee.FirstName} {employee.LastName} " +
        $"assigned to {project.Name}."
    );

    Console.ReadLine();
}


// =====================================================
// DELETE MENU
// =====================================================

void DeleteMenu()
{
    Console.Clear();

    Console.WriteLine("========== DELETE ==========");
    Console.WriteLine("1. Delete Employee");
    Console.WriteLine("2. Delete Department");
    Console.WriteLine("3. Delete Project");
    Console.WriteLine("0. Back");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            DeleteEmployee();
            break;

        case "2":
            DeleteDepartment();
            break;

        case "3":
            DeleteProject();
            break;
    }
}


// =====================================================
// DELETE EMPLOYEE
// =====================================================

void DeleteEmployee()
{
    Console.Clear();

    var employees = context.Employees
        .OrderBy(e => e.FirstName)
        .ToList();

    if (employees.Count == 0)
    {
        Console.WriteLine("No employees available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== EMPLOYEES ==========");

    for (int i = 0; i < employees.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {employees[i].FirstName} {employees[i].LastName}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Employee: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > employees.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var employee = employees[choice - 1];

    Console.WriteLine();
    Console.WriteLine(
        $"Delete {employee.FirstName} {employee.LastName}?"
    );
    Console.Write("Type Y to confirm: ");

    string? confirm = Console.ReadLine();

    if (confirm?.ToLower() != "y")
    {
        Console.WriteLine("Delete cancelled.");
        Console.ReadLine();
        return;
    }

    var employeeProjects = context.EmployeeProjects
        .Where(ep => ep.EmployeeId == employee.Id)
        .ToList();

    context.EmployeeProjects.RemoveRange(employeeProjects);
    context.Employees.Remove(employee);

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Employee deleted successfully!");

    Console.ReadLine();
}


// =====================================================
// DELETE DEPARTMENT
// =====================================================

void DeleteDepartment()
{
    Console.Clear();

    var departments = context.Departments
        .Include(d => d.Employees)
        .OrderBy(d => d.Name)
        .ToList();

    if (departments.Count == 0)
    {
        Console.WriteLine("No departments available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== DEPARTMENTS ==========");

    for (int i = 0; i < departments.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {departments[i].Name}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Department: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > departments.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var department = departments[choice - 1];

    if (department.Employees.Count > 0)
    {
        Console.WriteLine();
        Console.WriteLine(
            "Cannot delete this department because it has employees."
        );

        Console.WriteLine(
            "Please assign the employees to another department first."
        );

        Console.ReadLine();
        return;
    }

    Console.WriteLine();
    Console.WriteLine(
        $"Delete department '{department.Name}'?"
    );

    Console.Write("Type Y to confirm: ");

    string? confirm = Console.ReadLine();

    if (confirm?.ToLower() != "y")
    {
        Console.WriteLine("Delete cancelled.");
        Console.ReadLine();
        return;
    }

    context.Departments.Remove(department);
    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Department deleted successfully!");

    Console.ReadLine();
}


// =====================================================
// DELETE PROJECT
// =====================================================

void DeleteProject()
{
    Console.Clear();

    var projects = context.Projects
        .OrderBy(p => p.Name)
        .ToList();

    if (projects.Count == 0)
    {
        Console.WriteLine("No projects available.");
        Console.ReadLine();
        return;
    }

    Console.WriteLine("========== PROJECTS ==========");

    for (int i = 0; i < projects.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {projects[i].Name}"
        );
    }

    Console.WriteLine();
    Console.Write("Choose Project: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) ||
        choice < 1 ||
        choice > projects.Count)
    {
        Console.WriteLine("Invalid choice.");
        Console.ReadLine();
        return;
    }

    var project = projects[choice - 1];

    Console.WriteLine();
    Console.WriteLine(
        $"Delete project '{project.Name}'?"
    );

    Console.Write("Type Y to confirm: ");

    string? confirm = Console.ReadLine();

    if (confirm?.ToLower() != "y")
    {
        Console.WriteLine("Delete cancelled.");
        Console.ReadLine();
        return;
    }

    var employeeProjects = context.EmployeeProjects
        .Where(ep => ep.ProjectId == project.Id)
        .ToList();

    context.EmployeeProjects.RemoveRange(employeeProjects);
    context.Projects.Remove(project);

    context.SaveChanges();

    Console.WriteLine();
    Console.WriteLine("Project deleted successfully!");

    Console.ReadLine();
}