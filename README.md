

\# 🎓 XPRESS-LEARN



A high-performance Learning Management System built with ASP.NET Core, SQL Server, and Dapper.



\---



\## 📋 Overview



XPRESS-LEARN is a full-featured LMS platform where students can enroll in courses, track their learning progress, and compete on leaderboards. Instructors manage course content while administrators oversee the entire platform.



\---



\## ✨ Features



| Feature | Description |

|---------|-------------|

| \*\*Multi-Role System\*\* | Students, Instructors, and Admins with role-based permissions |

| \*\*Course Management\*\* | Create, edit, and organize courses with thumbnail uploads |

| \*\*Progress Tracking\*\* | Real-time score tracking, completion status, and time analytics |

| \*\*Leaderboards\*\* | Category-based rankings to gamify learning |

| \*\*Auto Seeding\*\* | 500+ users, courses, and attempts generated on startup |

| \*\*Cloud Storage\*\* | Image uploads via Cloudinary CDN |



\---



\## 🛠️ Tech Stack



| Layer | Technology |

|-------|------------|

| \*\*Backend\*\* | ASP.NET Core 8 |

| \*\*Database\*\* | SQL Server |

| \*\*ORM\*\* | Dapper (micro-ORM) |

| \*\*File Storage\*\* | Cloudinary |

| \*\*API Documentation\*\* | Swagger/OpenAPI |



\---



\## 🗄️ Database Schema



\### Users Table

| Column | Type | Description |

|--------|------|-------------|

| `Id` | `INT` | Primary Key |

| `FirstName` | `NVARCHAR(100)` | User's first name |

| `LastName` | `NVARCHAR(100)` | User's last name |

| `Email` | `NVARCHAR(255)` | Unique login email |

| `PasswordHash` | `NVARCHAR(255)` | BCrypt hashed password |

| `Role` | `INT` | `0`=Student, `1`=Instructor, `2`=Admin |

| `Bio` | `NVARCHAR(500)` | User biography |

| `IsActive` | `BIT` | Account status |

| `CreatedAt` | `DATETIME` | Registration timestamp |



\### Categories Table

| Column | Type | Description |

|--------|------|-------------|

| `Id` | `INT` | Primary Key |

| `Name` | `NVARCHAR(100)` | Unique category name |

| `Description` | `NVARCHAR(500)` | Category details |



\### Courses Table

| Column | Type | Description |

|--------|------|-------------|

| `Id` | `INT` | Primary Key |

| `Title` | `NVARCHAR(255)` | Course title |

| `Description` | `NVARCHAR(MAX)` | Full course description |

| `CategoryId` | `INT` | FK → Categories |

| `InstructorId` | `INT` | FK → Users |

| `ThumbnailUrl` | `NVARCHAR(500)` | Cloudinary image URL |

| `Price` | `DECIMAL(10,2)` | Course price |

| `DurationMinutes` | `INT` | Estimated completion time |

| `Status` | `INT` | `0`=Draft, `1`=Published, `2`=Archived |



\### Attempts Table

| Column | Type | Description |

|--------|------|-------------|

| `Id` | `INT` | Primary Key |

| `UserId` | `INT` | FK → Users |

| `CourseId` | `INT` | FK → Courses |

| `Score` | `DECIMAL(5,2)` | Percentage score (0-100) |

| `ProgressPercent` | `INT` | Completion percentage |

| `IsCompleted` | `BIT` | Course finished flag |

| `StartedAt` | `DATETIME` | Enrollment date |

| `CompletedAt` | `DATETIME` | Finish date (nullable) |

| `LastAccessedAt` | `DATETIME` | Latest activity |



\---



\## 📊 Stored Procedures



\### User Management

```sql

sp\_GetUserByEmail      -- Login authentication

sp\_CreateUser          -- Registration

sp\_UpdateUser          -- Profile updates

sp\_GetUserById         -- Single user lookup

sp\_GetAllUsers         -- List all users

sp\_DeleteUser          -- Soft delete (deactivate)

```



\### Course Operations

```sql

sp\_GetAllCourses       -- List published courses

sp\_GetCourseById       -- Single course details

sp\_CreateCourse        -- New course creation

sp\_UpdateCourse        -- Modify course data

sp\_DeleteCourse        -- Soft delete (archive)

sp\_GetAllCategories    -- List categories

```



\### Attempt Tracking

```sql

sp\_GetAttemptsByUser   -- User's learning history

sp\_GetAttemptsByCourse -- Course enrollment stats

sp\_CreateAttempt       -- Start new attempt

sp\_UpdateAttempt       -- Update progress/score

sp\_GetAllAttempts      -- Admin overview

sp\_GetAttemptById      -- Single attempt lookup

sp\_DeleteAttempt       -- Remove attempt record

```



\### Analytics \& Reporting

```sql

sp\_GetCategoryLeaderboard  -- Top performers by category

sp\_GetOverallStats         -- Platform-wide metrics

```



\---



\## 🌱 Data Seeding



On first run, the application automatically populates:



| Entity | Count | Details |

|--------|-------|---------|

| \*\*Categories\*\* | 10 | Diverse learning topics |

| \*\*Users\*\* | 500 | 2 Admins, 48 Instructors, 450 Students |

| \*\*Courses\*\* | 500 | Distributed across categories |

| \*\*Attempts\*\* | 500 | Simulated learning activity |



> \*\*Default Password:\*\* `Password123!` (all seeded users)  

> \*\*Security:\*\* All passwords hashed with BCrypt



\---





\## 🚀 Quick Start



\### Prerequisites

\- \[.NET 8 SDK](https://dotnet.microsoft.com/download)

\- \[SQL Server](https://www.microsoft.com/sql-server) (LocalDB or full instance)

\- \[Cloudinary Account](https://cloudinary.com) (for image uploads)



\### 1. Clone Repository

```bash

git clone https://github.com/Nditech14/XpressLearn.git

cd XpressLearn

```



\### 2. Create Database

```sql

\-- In SQL Server Management Studio or Azure Data Studio

CREATE DATABASE XpressLearnDb;

```



\### 3. Run Database Scripts

Execute in order:

1\. `Database/Schema.sql` — Creates tables

2\. `Database/StoredProcedures.sql` — Creates stored procedures



\### 4. Configure Connection Strings

Edit `WebApi/appsettings.json`:

```json

{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Server=localhost;Database=XpressLearnDb;Trusted\_Connection=True;TrustServerCertificate=True"

&#x20; }

}

```



\### 5. Configure Cloudinary

Add to `appsettings.json`:

```json

{

&#x20; "Cloudinary": {

&#x20;   "CloudName": "your\_cloud\_name",

&#x20;   "ApiKey": "your\_api\_key",

&#x20;   "ApiSecret": "your\_api\_secret"

&#x20; }

}

```



\### 6. Run Application

```bash

cd WebApi

dotnet run

```



\### 7. Access API

\- \*\*Swagger UI:\*\* `https://localhost:7173/swagger`

\- \*\*API Base:\*\* `https://localhost:7173/api`



\---



\## 📁 Project Structure



```

XpressLearn/

├── 📂 XpressLearn.Domain/          # Entity models

├── 📂 XpressLearn.Core/            # Interfaces \& DTOs

├── 📂 XpressLearn.Infrastructure/  # Data access (Dapper)

├── 📂 XpressLearn.Application/     # Business logic \& services

├── 📂 WebApi/                      # API controllers \& middleware

└── 📂 Database/                    # SQL scripts

&#x20;   ├── Schema.sql

&#x20;   └── StoredProcedures.sql

```



\---



\## 👤 Author



\*\*Nditech14\*\*



\[!\[GitHub](https://img.shields.io/badge/GitHub-Nditech14-181717?style=flat\&logo=github)](https://github.com/Nditech14)



\---







\*Built with .NET 8 and SQL Server for high-performance learning management.\*

