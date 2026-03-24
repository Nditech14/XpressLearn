-- Clean Courses Data
-- Status: 0=Draft, 1=Published, 2=Archived
-- CategoryId: 1-10

-- Insert 500 courses with a loop
DECLARE @c INT = 1;
DECLARE @title VARCHAR(200), @catId INT, @instId INT, @price DECIMAL(10,2), @duration INT, @status INT;

WHILE @c <= 500
BEGIN
    SET @title = CASE (@c % 50)
        WHEN 0 THEN 'Complete Web Development Bootcamp'
        WHEN 1 THEN 'Advanced Data Science with Python'
        WHEN 2 THEN 'iOS & SwiftUI Masterclass'
        WHEN 3 THEN 'AWS Certified Solutions Architect'
        WHEN 4 THEN 'The Complete Cybersecurity Course'
        WHEN 5 THEN 'SQL Mastery: From Zero to Hero'
        WHEN 6 THEN 'Software Architecture & Design Patterns'
        WHEN 7 THEN 'UI/UX Design Complete Course'
        WHEN 8 THEN 'Agile & Scrum Project Management'
        WHEN 9 THEN 'Power BI & Business Intelligence'
        WHEN 10 THEN 'React.js: The Complete Guide'
        WHEN 11 THEN 'Machine Learning A-Z with Python'
        WHEN 12 THEN 'Flutter & Dart Complete Bootcamp'
        WHEN 13 THEN 'Microsoft Azure Administrator AZ-104'
        WHEN 14 THEN 'Ethical Hacking & Penetration Testing'
        WHEN 15 THEN 'PostgreSQL for Developers'
        WHEN 16 THEN 'Microservices with .NET Core'
        WHEN 17 THEN 'Figma UI Design Masterclass'
        WHEN 18 THEN 'PMP Certification Exam Prep'
        WHEN 19 THEN 'Tableau Desktop Specialist'
        WHEN 20 THEN 'TypeScript & Modern JavaScript'
        WHEN 21 THEN 'Deep Learning with TensorFlow'
        WHEN 22 THEN 'Android Development with Kotlin'
        WHEN 23 THEN 'Google Cloud Professional Architect'
        WHEN 24 THEN 'CompTIA Security+ SY0-701'
        WHEN 25 THEN 'MongoDB: The Complete Guide'
        WHEN 26 THEN 'Domain-Driven Design Fundamentals'
        WHEN 27 THEN 'UX Research & Strategy'
        WHEN 28 THEN 'Lean Six Sigma Green Belt'
        WHEN 29 THEN 'Data Analysis with Python & Pandas'
        WHEN 30 THEN 'Vue.js 3: The Complete Guide'
        WHEN 31 THEN 'Natural Language Processing with Python'
        WHEN 32 THEN 'React Native Masterclass'
        WHEN 33 THEN 'Terraform Infrastructure as Code'
        WHEN 34 THEN 'CISSP Certification Prep'
        WHEN 35 THEN 'Redis: The Complete Guide'
        WHEN 36 THEN 'Clean Architecture in .NET'
        WHEN 37 THEN 'Adobe XD UI/UX Design'
        WHEN 38 THEN 'Kanban & Agile Project Management'
        WHEN 39 THEN 'Business Analytics with Excel'
        WHEN 40 THEN 'Next.js: The React Framework'
        WHEN 41 THEN 'Computer Vision with OpenCV'
        WHEN 42 THEN 'SwiftUI & iOS Development'
        WHEN 43 THEN 'Docker & Kubernetes: The Complete Guide'
        WHEN 44 THEN 'CEH Certified Ethical Hacker'
        WHEN 45 THEN 'Database Design & Modeling'
        WHEN 46 THEN 'CQRS & Event Sourcing Patterns'
        WHEN 47 THEN 'Prototyping with Figma'
        WHEN 48 THEN 'SAFe Agilist Certification Prep'
        WHEN 49 THEN 'Data Storytelling & Visualization'
        ELSE CONCAT('Course ', @c, ': Professional Development')
    END;
    
    -- Add "Advanced" or "Masterclass" for some courses
    IF @c % 7 = 0
        SET @title = @title + ' - Advanced';
    ELSE IF @c % 11 = 0
        SET @title = @title + ' Masterclass';
    
    SET @catId = (@c % 10) + 1;
    SET @instId = (@c % 50) + 1;
    SET @price = ROUND(29.99 + (RAND() * 170), 2);
    SET @duration = 120 + (@c % 480);
    
    -- Status: 70% Published, 15% Draft, 15% Archived
    IF @c % 10 = 0
        SET @status = 2;  -- Archived
    ELSE IF @c % 7 = 0
        SET @status = 0;  -- Draft
    ELSE
        SET @status = 1;  -- Published
    
    INSERT INTO Courses (Title, Description, CategoryId, InstructorId, Price, DurationMinutes, Status)
    VALUES (
        @title,
        CONCAT('This comprehensive course covers everything you need to know about ', @title, '. Includes hands-on projects, real-world examples, and expert guidance to help you master the subject.'),
        @catId,
        @instId,
        @price,
        @duration,
        @status
    );
    
    SET @c = @c + 1;
END;