# 🎓 Course Management System

A full-stack web application built with **ASP.NET Core 8 MVC**, **Entity Framework Core**, and **SQLite**.

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- VS Code with **C# Dev Kit** extension

### Installation

```bash
# 1. Clone the repository
git clone <your-repo-url>
cd CourseManagement

# 2. Restore NuGet packages
dotnet restore

# 3. Apply database migrations
dotnet ef database update

# 4. Run the application
dotnet run
```

Open your browser at `https://localhost:5001`

---

## 📐 ER Diagram

```
Students ─────────────────── Enrollments ─────────────────── Courses
  Id (PK)                      Id (PK)                         Id (PK)
  FirstName                    StudentId (FK)                  Title
  LastName                     CourseId (FK)                   Code
  Email                        Grade                           Description
  Phone                        Status                          Credits
  DateOfBirth                  Notes                           Instructor
  EnrolledAt                   EnrolledAt                      MaxCapacity
                                                               StartDate
                                                               EndDate
                                                               IsActive


RecordTypes ──────── RecordTypeFields         Records ──────── RecordFieldValues
  Id (PK)              Id (PK)                  Id (PK)          Id (PK)
  Name                 RecordTypeId (FK)         RecordTypeId(FK) RecordId (FK)
  Description          FieldName                 CreatedAt        RecordTypeFieldId (FK)
  CreatedAt            FieldDataType             UpdatedAt        Value
                       IsRequired
                       DisplayOrder
```

---

## 🗺️ Routes

| Route | Description |
|-------|-------------|
| `GET  /` | Dashboard with stats |
| `GET  /Students` | List all students |
| `GET  /Students/Create` | Add student form |
| `POST /Students/Create` | Save new student |
| `GET  /Students/Details/{id}` | Student profile + enrolled courses |
| `GET  /Students/Edit/{id}` | Edit form |
| `POST /Students/Edit/{id}` | Save changes |
| `GET  /Students/Delete/{id}` | Confirm deletion |
| `POST /Students/Delete/{id}` | Execute deletion |
| `GET  /Courses` | List all courses (card view) |
| `GET  /Courses/Create` | Add course form |
| `POST /Courses/Create` | Save new course |
| `GET  /Courses/Details/{id}` | Course info + enrolled students |
| `GET  /Courses/Edit/{id}` | Edit course |
| `POST /Courses/Edit/{id}` | Save changes |
| `GET  /Enrollments` | List all enrollments |
| `GET  /Enrollments/Create` | Enroll student in course |
| `GET  /Enrollments/Edit/{id}` | Edit enrollment |
| `GET  /Admin/RecordTypes` | Admin panel — record type list |
| `GET  /Admin/RecordTypes/Create` | Create a new record type |
| `GET  /Admin/RecordTypes/{id}/Fields` | Manage fields for a type |
| `GET  /Records` | Hub for dynamic records |
| `GET  /Records/List/{id}` | All records of a type |
| `GET  /Records/Create/{id}` | Create a record (dynamic form) |
| `GET  /Records/Details/{id}` | View a record |
| `GET  /Records/Edit/{id}` | Edit a record |
| `GET  /Records/ExportJson/{id}` | Export records as JSON |
| `GET  /Records/ExportCsv/{id}` | Export records as CSV |

---

## ✅ Features by Stage

### Stage 1 — Basic CRUD
- [x] Students CRUD (5 routes)
- [x] Courses CRUD (5 routes)
- [x] Enrollments CRUD
- [x] SQLite + EF Core Code-First
- [x] Navigation properties & FK relationships

### Stage 2 — Relational Features
- [x] Student Details shows enrolled courses
- [x] Course Details shows enrolled students
- [x] Search, sort, filter on all list pages
- [x] ViewModels (no entity exposure in views)
- [x] Async database calls
- [x] Duplicate validation (email, course code, enrollment)

### Stage 3 — Dynamic Model (EAV)
- [x] `RecordTypes`, `RecordTypeFields`, `Records`, `RecordFieldValues`
- [x] EAV pattern — no schema changes for new types

### Stage 4 — Admin Panel
- [x] Create / edit / delete record types
- [x] Add / delete fields per type (name, datatype, required, order)
- [x] Dynamic CRUD for any record type
- [x] Forms generated at runtime from field definitions
- [x] Supports `string`, `int`, `date`, `bool` data types

### Stage 5 — Advanced Features
- [x] Pagination (Students, Courses, Enrollments)
- [x] JSON export per record type
- [x] CSV export per record type

---

## 🏗️ Architecture

```
Controllers/     ← HTTP routing, input handling
Services/        ← Business logic, DB queries
ViewModels/      ← Typed data shapes for views (no entity leakage)
Models/          ← EF Core domain entities
Data/            ← DbContext
Views/           ← Razor templates
```

**Design patterns used:**
- Repository / Service layer
- Dependency Injection (built-in .NET DI)
- ViewModel pattern
- EAV (Entity-Attribute-Value) for dynamic records
