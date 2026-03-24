using BCrypt.Net;
using Dapper;
using XpressLearn.Infrastructure.Data;

namespace XpressLearn.Infrastructure.Data
{
    public class DataSeeder
    {
        private readonly IDbConnectionFactory _db;

        public DataSeeder(IDbConnectionFactory db) => _db = db;

        public async Task SeedAsync()
        {
            using var conn = _db.CreateConnection();

            // Check if already seeded
            var userCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users");
            if (userCount > 5)
            {
                Console.WriteLine($"Database already has {userCount} users — skipping seed.");
                return;
            }

            Console.WriteLine("Seeding database with fresh data...");

            await SeedCategoriesAsync(conn);
            await SeedUsersAsync(conn);
            await SeedCoursesAsync(conn);
            await SeedAttemptsAsync(conn);

            Console.WriteLine("✓ Database seeded successfully.");
        }

        // ── Categories ───────────────────────────────────────────
        private async Task SeedCategoriesAsync(System.Data.IDbConnection conn)
        {
            var categories = new[]
            {
                ("Web Development",       "HTML, CSS, JavaScript, React, Angular, Vue"),
                ("Data Science",          "Python, R, Machine Learning, Deep Learning"),
                ("Mobile Development",    "iOS, Android, Flutter, React Native"),
                ("Cloud & DevOps",        "AWS, Azure, GCP, Docker, Kubernetes, CI/CD"),
                ("Cybersecurity",         "Ethical Hacking, Penetration Testing, SIEM"),
                ("Databases",             "SQL Server, PostgreSQL, MongoDB, Redis"),
                ("Software Architecture", "Design Patterns, Microservices, DDD, CQRS"),
                ("UI/UX Design",          "Figma, Adobe XD, Wireframing, Prototyping"),
                ("Project Management",    "Agile, Scrum, Kanban, PMP, PRINCE2"),
                ("Business Intelligence", "Power BI, Tableau, SSRS, Data Warehousing")
            };

            foreach (var (name, desc) in categories)
            {
                await conn.ExecuteAsync(
                    "INSERT INTO Categories (Name, Description) VALUES (@Name, @Description)",
                    new { Name = name, Description = desc });
            }

            Console.WriteLine("  ✓ Categories seeded (10 rows).");
        }

        // ── Users (500 total) ────────────────────────────────────
        private async Task SeedUsersAsync(System.Data.IDbConnection conn)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword("Password123!");

            // 2 Admins
            await conn.ExecuteAsync(
                "INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio) VALUES (@FirstName, @LastName, @Email, @PasswordHash, @Role, @Bio)",
                new { FirstName = "Alice", LastName = "Admin", Email = "alice.admin@xpresslearn.io", PasswordHash = hash, Role = 2, Bio = "Platform administrator" });

            await conn.ExecuteAsync(
                "INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio) VALUES (@FirstName, @LastName, @Email, @PasswordHash, @Role, @Bio)",
                new { FirstName = "Robert", LastName = "Admin", Email = "robert.admin@xpresslearn.io", PasswordHash = hash, Role = 2, Bio = "Platform co-administrator" });

            // 48 Instructors
            var instructorFirstNames = new[] {
                "James","Mary","John","Patricia","Michael","Jennifer","William","Linda",
                "David","Barbara","Richard","Susan","Joseph","Jessica","Thomas","Sarah",
                "Charles","Karen","Christopher","Lisa","Daniel","Nancy","Matthew","Betty",
                "Anthony","Margaret","Mark","Sandra","Donald","Ashley","Steven","Dorothy",
                "Paul","Kimberly","Andrew","Emily","Kenneth","Donna","George","Michelle",
                "Joshua","Carol","Kevin","Amanda","Brian","Melissa","Timothy","Deborah"
            };

            var instructorLastNames = new[] {
                "Smith","Johnson","Williams","Brown","Jones","Garcia","Miller","Davis",
                "Rodriguez","Martinez","Hernandez","Lopez","Gonzalez","Wilson","Anderson","Thomas",
                "Taylor","Moore","Jackson","Martin","Lee","Perez","Thompson","White",
                "Harris","Sanchez","Clark","Ramirez","Lewis","Robinson","Walker","Young",
                "Allen","King","Wright","Scott","Torres","Nguyen","Hill","Flores",
                "Green","Adams","Nelson","Baker","Hall","Rivera","Campbell","Mitchell"
            };

            for (int i = 0; i < 48; i++)
            {
                var fn = instructorFirstNames[i % instructorFirstNames.Length];
                var ln = instructorLastNames[i % instructorLastNames.Length];
                var email = $"{fn.ToLower()}.{ln.ToLower()}{i + 1}@xpresslearn.io";

                await conn.ExecuteAsync(
                    "INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio) VALUES (@FirstName, @LastName, @Email, @PasswordHash, @Role, @Bio)",
                    new
                    {
                        FirstName = fn,
                        LastName = ln,
                        Email = email,
                        PasswordHash = hash,
                        Role = 1,
                        Bio = $"Expert instructor with {(i % 15) + 2} years of industry experience."
                    });
            }

            // 450 Students
            var studentFirstNames = new[] {
                "Liam","Emma","Noah","Olivia","Elijah","Ava","Oliver","Isabella",
                "James","Sophia","Aiden","Mia","Lucas","Charlotte","Mason","Amelia",
                "Ethan","Harper","Alexander","Evelyn","Henry","Abigail","Sebastian","Emily",
                "Jack","Elizabeth","Owen","Mila","Samuel","Ella","Matthew","Avery",
                "Joseph","Sofia","Levi","Camila","Mateo","Aria","David","Scarlett",
                "Carter","Luna","Julian","Grace","Luke","Chloe","Wyatt","Victoria",
                "John","Madison"
            };

            var studentLastNames = new[] {
                "Parker","Evans","Edwards","Collins","Stewart","Sanchez","Morris","Rogers",
                "Reed","Cook","Morgan","Bell","Murphy","Bailey","Rivera","Cooper",
                "Richardson","Cox","Howard","Ward","Torres","Peterson","Gray","Ramirez",
                "Watson","Brooks","Kelly","Sanders","Price","Bennett","Wood","Barnes",
                "Ross","Henderson","Coleman","Jenkins","Perry","Powell","Long","Patterson",
                "Hughes","Flores","Washington","Butler","Simmons","Foster","Gonzales","Bryant",
                "Alexander","Mitchell"
            };

            for (int s = 0; s < 450; s++)
            {
                var fn = studentFirstNames[s % studentFirstNames.Length];
                var ln = studentLastNames[s % studentLastNames.Length];
                var email = $"{fn.ToLower()}.{ln.ToLower()}{s + 1}@student.io";

                await conn.ExecuteAsync(
                    "INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio) VALUES (@FirstName, @LastName, @Email, @PasswordHash, @Role, @Bio)",
                    new
                    {
                        FirstName = fn,
                        LastName = ln,
                        Email = email,
                        PasswordHash = hash,
                        Role = 0,
                        Bio = $"Passionate student eager to learn and grow in the tech industry."
                    });
            }

            Console.WriteLine("  ✓ Users seeded (2 admins, 48 instructors, 450 students) — Total: 500 users.");
        }

        // ── Courses (500 rows) ───────────────────────────────────
        private async Task SeedCoursesAsync(System.Data.IDbConnection conn)
        {
            var categoryIds = (await conn.QueryAsync<int>("SELECT Id FROM Categories ORDER BY Id")).ToList();
            var instructorIds = (await conn.QueryAsync<int>("SELECT Id FROM Users WHERE Role = 1 ORDER BY Id")).ToList();

            var courseTitles = new[]
            {
                "Complete Web Development Bootcamp", "Advanced Data Science with Python",
                "iOS & SwiftUI Masterclass", "AWS Certified Solutions Architect",
                "The Complete Cybersecurity Course", "SQL Mastery: From Zero to Hero",
                "Software Architecture & Design Patterns", "UI/UX Design Complete Course",
                "Agile & Scrum Project Management", "Power BI & Business Intelligence",
                "React.js: The Complete Guide", "Machine Learning A-Z with Python",
                "Flutter & Dart Complete Bootcamp", "Microsoft Azure Administrator AZ-104",
                "Ethical Hacking & Penetration Testing", "PostgreSQL for Developers",
                "Microservices with .NET Core", "Figma UI Design Masterclass",
                "PMP Certification Exam Prep", "Tableau Desktop Specialist",
                "TypeScript & Modern JavaScript", "Deep Learning with TensorFlow",
                "Android Development with Kotlin", "Google Cloud Professional Architect",
                "CompTIA Security+ SY0-701", "MongoDB: The Complete Guide",
                "Domain-Driven Design Fundamentals", "UX Research & Strategy",
                "Lean Six Sigma Green Belt", "Data Analysis with Python & Pandas",
                "Vue.js 3: The Complete Guide", "Natural Language Processing with Python",
                "React Native Masterclass", "Terraform Infrastructure as Code",
                "CISSP Certification Prep", "Redis: The Complete Guide",
                "Clean Architecture in .NET", "Adobe XD UI/UX Design",
                "Kanban & Agile Project Management", "Business Analytics with Excel",
                "Next.js: The React Framework", "Computer Vision with OpenCV",
                "Docker & Kubernetes: The Complete Guide", "CEH Certified Ethical Hacker",
                "Database Design & Modeling", "CQRS & Event Sourcing Patterns",
                "Prototyping with Figma", "SAFe Agilist Certification Prep",
                "Data Storytelling & Visualization", "Angular: The Complete Guide"
            };

            var random = new Random(42);

            for (int c = 0; c < 500; c++)
            {
                var baseTitle = courseTitles[c % courseTitles.Length];
                var title = c < courseTitles.Length
                    ? baseTitle
                    : $"{baseTitle} - Level {c / courseTitles.Length + 1}";

                var catId = categoryIds[c % categoryIds.Count];
                var instId = instructorIds[c % instructorIds.Count];
                var price = Math.Round(29.99 + random.NextDouble() * 170, 2);
                var duration = 120 + random.Next(0, 480);

                // Status: 70% Published, 15% Draft, 15% Archived
                int status;
                if (c % 10 == 0)
                    status = 2;  // Archived
                else if (c % 7 == 0)
                    status = 0;  // Draft
                else
                    status = 1;  // Published

                await conn.ExecuteAsync(
                    @"INSERT INTO Courses (Title, Description, CategoryId, InstructorId, Price, DurationMinutes, Status)
                      VALUES (@Title, @Description, @CategoryId, @InstructorId, @Price, @DurationMinutes, @Status)",
                    new
                    {
                        Title = title,
                        Description = $"A comprehensive course covering all aspects of {title}. Includes hands-on projects, real-world examples, and expert guidance to help you master the subject.",
                        CategoryId = catId,
                        InstructorId = instId,
                        Price = price,
                        DurationMinutes = duration,
                        Status = status
                    });
            }

            Console.WriteLine("  ✓ Courses seeded (500 rows).");
        }

        // ── Attempts (500 rows) ──────────────────────────────────
        private async Task SeedAttemptsAsync(System.Data.IDbConnection conn)
        {
            var studentIds = (await conn.QueryAsync<int>("SELECT Id FROM Users WHERE Role = 0 ORDER BY Id")).ToList();
            var courseIds = (await conn.QueryAsync<int>("SELECT Id FROM Courses ORDER BY Id")).ToList();

            var random = new Random(42);

            for (int a = 0; a < 500; a++)
            {
                var userId = studentIds[a % studentIds.Count];
                var courseId = courseIds[a % courseIds.Count];
                var score = Math.Round(10 + random.NextDouble() * 90, 2);
                var progress = (int)score;
                var completed = progress >= 90;
                var startedAt = DateTime.UtcNow.AddDays(-(a % 365));
                var completedAt = completed
                    ? (DateTime?)startedAt.AddHours(random.Next(1, 72))
                    : null;
                var lastAccessed = startedAt.AddMinutes(random.Next(0, 1440));

                await conn.ExecuteAsync(
                    @"INSERT INTO Attempts (UserId, CourseId, Score, ProgressPercent, IsCompleted, StartedAt, CompletedAt, LastAccessedAt)
                      VALUES (@UserId, @CourseId, @Score, @ProgressPercent, @IsCompleted, @StartedAt, @CompletedAt, @LastAccessedAt)",
                    new
                    {
                        UserId = userId,
                        CourseId = courseId,
                        Score = score,
                        ProgressPercent = progress,
                        IsCompleted = completed,
                        StartedAt = startedAt,
                        CompletedAt = completedAt,
                        LastAccessedAt = lastAccessed
                    });
            }

            Console.WriteLine("  ✓ Attempts seeded (500 rows).");
        }
    }
}
