
# 🔗 URL Shortener System

### A URL Shortening Application Built with ASP.NET Core

**C# | ASP.NET Core Web API | Entity Framework Core | PostgreSQL**

A URL shortening application developed by **Omar Allozi** using C# and ASP.NET Core.

The system converts long URLs into shorter, manageable links, handles redirection to original destinations, and tracks link usage through a database-driven backend.

---

## 🚀 Key Features

### 🔗 URL Shortening
- Generate shortened links from long URLs
- Create unique short URL identifiers
- Store original and shortened URLs

### 🔄 Automatic Redirection
- Redirect short links to their original URLs
- Handle URL lookup through the backend

### 📊 Click Tracking
- Track the number of visits to shortened links
- Store link usage information
- Support basic link analytics

### 🌐 RESTful API
- Backend API developed with ASP.NET Core
- Structured HTTP request handling
- Integration with database operations

### 🗄️ Database Integration
- PostgreSQL for persistent storage
- Entity Framework Core for data access
- Organized management of URL records

### 💻 Web Interface
- Simple interface for submitting long URLs
- Display generated shortened links
- User-friendly link creation workflow

---

## 🛠️ Technology Stack

| Layer | Technologies |
|------|--------------|
| Programming Language | C# |
| Backend | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| API Architecture | REST APIs |
| Frontend | HTML, CSS, JavaScript |
| Version Control | Git, GitHub |

---

## 🏗️ System Architecture

The system uses a database-driven backend architecture.

```text
           Web Interface
                 |
                 v
         ASP.NET Core API
                 |
                 v
       Application Logic
                 |
                 v
      Entity Framework Core
                 |
                 v
            PostgreSQL
```

### URL Redirection Workflow

```text
User opens short URL
          |
          v
ASP.NET Core receives request
          |
          v
Find original URL in database
          |
          v
Update click tracking
          |
          v
Redirect to original URL
```

---

## 💻 Getting Started

### Prerequisites

Before running the project, install:

- .NET SDK compatible with the project
- PostgreSQL
- Git
- A code editor such as Visual Studio or VS Code

### 1. Clone the Repository

```bash
git clone https://github.com/alshawq/url-shortener-system.git
cd url-shortener-system
```

### 2. Restore Dependencies

Navigate to the folder containing the project's `.csproj` file.

```bash
dotnet restore
```

### 3. Configure PostgreSQL

Create a PostgreSQL database for the application.

Configure the connection string according to the database settings used in the project.

Example connection string format:

```text
Host=localhost;Port=5432;Database=url_shortener;Username=postgres;Password=YOUR_PASSWORD
```

The actual database name and configuration must match the application's source code.

For security, never publish real passwords or production connection strings.

### 4. Initialize the Database

Apply any database initialization or Entity Framework Core migration steps required by the project.

### 5. Run the Application

From the directory containing the application project:

```bash
dotnet run
```

The local application URL depends on its launch configuration.

---

## 📷 Screenshots

Screenshots of the application can be added here:

- Main interface
- URL generation
- Shortened link result
- Click tracking

---

## 🎯 Project Objectives

- Simplify sharing long URLs
- Build a RESTful backend using C#
- Practice database integration with PostgreSQL
- Implement URL redirection workflows
- Track shortened link usage
- Develop maintainable web application components

---

## ✅ Project Status

**Completed**

The project demonstrates practical backend development using ASP.NET Core, Entity Framework Core, and PostgreSQL.

---

## 👨‍💻 Developer

**Omar Allozi**

Full-Stack Developer  
Amman, Jordan

### Connect With Me

**GitHub:**  
https://github.com/alshawq

**LinkedIn:**  
https://www.linkedin.com/in/omar-allozi-612b69451

---

⭐ Explore the repository to learn more about the implementation.

**Developed by Omar Allozi**
