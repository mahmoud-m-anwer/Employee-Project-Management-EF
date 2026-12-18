# Employee & Project Management System (EF Core)

<p align="center">
  <img src="docs/console-demo.jpg" alt="Employee Project Management Console Output" width="760" />
</p>

A clean **C# (.NET 10)** console application built with **Entity Framework Core** and **SQLite** to demonstrate Code-First database design, migrations, and relational CRUD operations.

Built during the **ITI — Web Development using .NET (144 hrs)** track.

---

## Architecture & Relationships

```mermaid
erDiagram
    DEPARTMENT ||--o{ EMPLOYEE : employs
    EMPLOYEE ||--o{ EMPLOYEE_PROJECT : assigned_to
    PROJECT ||--o{ EMPLOYEE_PROJECT : includes
```

- **One-to-Many:** Each `Department` has multiple `Employees` (`ForeignKey: DepartmentId`).
- **Many-to-Many:** `Employee` and `Project` are joined via `EmployeeProject` using a composite primary key `(EmployeeId, ProjectId)` configured via EF Core Fluent API in `AppDbContext.cs`.

---

## Features

- **Add:** Departments, Employees (assigned to a selected department), and Projects.
- **Display:** List departments, employees with their departments, and project assignments.
- **Edit & Delete:** Update entities and safely enforce relational rules (e.g., preventing deletion of a department that still has assigned employees, and cleaning up join records when deleting a project).
- **Code-First Migrations:** Includes `InitialCreate` migration (`Migrations/`).

---

## Tech Stack

- **Language / Runtime:** C# / `.NET 10`
- **ORM:** Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`)
- **Database:** SQLite (`EmployeeProjectManagement.db`)

---

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/mahmoud-m-anwer/Employee-Project-Management-EF.git
   cd Employee-Project-Management-EF/Project
   ```

2. **Apply EF Core migrations to create the SQLite database**
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```
