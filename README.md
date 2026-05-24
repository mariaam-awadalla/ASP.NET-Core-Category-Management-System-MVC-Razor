# ASP.NET Core Category Management System (MVC & Razor Pages)

A full CRUD web application built using ASP.NET Core with both MVC and Razor Pages architectures.

This project demonstrates practical backend and frontend development concepts including Entity Framework Core, SQL Server integration, Razor Syntax, Data Validation, Dependency Injection, Routing, and Responsive UI Design using Bootstrap.

---

# Features

- Full CRUD Operations
  - Create Categories
  - Read Categories
  - Update Categories
  - Delete Categories

- Built using:
  - ASP.NET Core MVC
  - ASP.NET Core Razor Pages

- Entity Framework Core Integration
- SQL Server Database
- Data Seeding using Fluent API
- Client-side & Server-side Validation
- Dependency Injection
- TempData Notifications
- Toastr Notifications
- Bootstrap 5 Responsive UI
- Clean Folder Structure
- Razor Syntax & Tag Helpers

---

# Technologies Used

- ASP.NET Core
- C#
- Entity Framework Core
- SQL Server
- Razor Pages
- MVC Architecture
- Bootstrap 5
- HTML5
- CSS3
- Toastr.js
- LINQ

---

# Project Structure

## MVC Version

- Models
- Views
- Controllers
- DbContext
- Routing
- CRUD Operations

## Razor Pages Version

- Razor Pages
- Page Models
- BindProperty
- OnGet / OnPost Handlers
- CRUD Operations

---

# Database Features

- SQL Server Connection
- Entity Framework Core Migrations
- Seed Data using `HasData()`
- DbContext Configuration

Example Seed Data:

```csharp
modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Action", DisplayOrder = 1 },
    new Category { Id = 2, Name = "SciFi", DisplayOrder = 2 },
    new Category { Id = 3, Name = "History", DisplayOrder = 3 }
);
```

---

# Validation Features

The project uses Data Annotations for validation:

- Required Fields
- Max Length Validation
- Range Validation

Example:

```csharp
[Required]
[MaxLength(30)]
public string Name { get; set; }

[Range(1,100)]
public int? DisplayOrder { get; set; }
```

---

# UI Features

- Bootstrap 5
- Responsive Tables
- Bootstrap Icons
- Toastr Notifications
- Shared Layout
- Partial Views

---

# Concepts Practiced

Through this project, I practiced:

- ASP.NET Core MVC Architecture
- Razor Pages Architecture
- CRUD Operations
- Entity Framework Core
- SQL Server Integration
- Dependency Injection
- Routing
- Razor Syntax
- Tag Helpers
- Form Handling
- Validation
- TempData
- LINQ Queries
- Clean UI Design

---

# How To Run The Project

1. Clone the repository

```bash
git clone https://github.com/mariaam-awadalla/ASP.NET-Core-Category-Management-System-MVC-Razor.git
```

2. Open the solution in Visual Studio

3. Update the connection string in:

```json
appsettings.json
```

4. Apply migrations

```bash
Update-Database
```

5. Run the project

---

# Future Improvements

- Authentication & Authorization
- Repository Pattern
- Unit Of Work Pattern
- Search Functionality
- Pagination
- Image Upload
- REST API Integration
- Async/Await Operations
- Clean Architecture

---
