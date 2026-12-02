# 📝 To-Do List System

A simple web-based task management application built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**.

The application allows users to organize and manage their personal tasks, including deadlines and PDF attachments.

##  Features

- Create and manage user profiles using names.
- Add, view, edit, and delete tasks.
- Associate each task with its owner.
- Set task deadlines.
- Upload PDF attachments for tasks.
- Store and manage data using SQL Server.

##  Technologies Used

- **C#**
- **ASP.NET Core MVC**
- **Entity Framework Core**
- **SQL Server**
- **LINQ**
- **Bootstrap 5**
- **HTML & CSS**

##  Project Structure

```text
To_Do_lList_System/
│
├── Areas/
│   └── To_Do_List/
│       ├── Controllers/
│       └── Views/
│
├── Models/
├── ViewModels/
├── Data/
├── wwwroot/
│   └── uploads/
│
└── Program.cs
```

## ⚙️ Getting Started

### Prerequisites

- Visual Studio
- .NET SDK
- SQL Server

### Installation

1. Clone the repository:

```bash
git clone YOUR_REPOSITORY_URL
```

2. Open the solution in Visual Studio.

3. Update the connection string in `appsettings.json` according to your SQL Server configuration.

4. Open Package Manager Console and run:

```powershell
Update-Database
```

5. Run the application.

##  Database Relationships

The application uses two main entities:

- **User:** Stores user information.
- **Task:** Stores task details and its associated user ID.

Relationship: One-to-Many (One User can have multiple Tasks).

##  Future Improvements

- User authentication and authorization.
- Task status management (Pending / Completed).
- Search and filtering tasks.
- Improved file validation and management.

---

**Developed as a practical project to apply ASP.NET Core MVC and Entity Framework Core concepts.**
