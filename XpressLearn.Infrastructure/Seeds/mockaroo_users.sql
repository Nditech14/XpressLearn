-- Clean Users Data
-- Role: 0=Student, 1=Instructor, 2=Admin
-- IsActive: 1=True, 0=False

-- Insert students (450 rows)
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio, IsActive) VALUES
('Liam', 'Smith', 'liam.smith1@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Passionate about learning new technologies', 1),
('Emma', 'Johnson', 'emma.johnson2@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Aspiring web developer', 1),
('Noah', 'Williams', 'noah.williams3@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Data science enthusiast', 1),
('Olivia', 'Brown', 'olivia.brown4@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Mobile app developer in training', 1),
('Elijah', 'Jones', 'elijah.jones5@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Cloud computing student', 1),
('Ava', 'Garcia', 'ava.garcia6@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Cybersecurity enthusiast', 1),
('Oliver', 'Miller', 'oliver.miller7@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Database design student', 1),
('Isabella', 'Davis', 'isabella.davis8@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Software architecture learner', 1),
('James', 'Rodriguez', 'james.rodriguez9@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'UI/UX design student', 1),
('Charlotte', 'Martinez', 'charlotte.martinez10@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Project management trainee', 1),
('Benjamin', 'Hernandez', 'benjamin.hernandez11@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Business intelligence student', 1),
('Amelia', 'Lopez', 'amelia.lopez12@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Full-stack developer in training', 1),
('Lucas', 'Gonzalez', 'lucas.gonzalez13@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Machine learning enthusiast', 1),
('Mia', 'Wilson', 'mia.wilson14@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'iOS app developer learner', 1),
('Mason', 'Anderson', 'mason.anderson15@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'DevOps student', 1),
('Harper', 'Thomas', 'harper.thomas16@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Ethical hacking student', 1),
('Ethan', 'Taylor', 'ethan.taylor17@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'SQL and database student', 1),
('Evelyn', 'Moore', 'evelyn.moore18@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Design patterns learner', 1),
('Alexander', 'Jackson', 'alexander.jackson19@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'UX research student', 1),
('Abigail', 'Martin', 'abigail.martin20@student.io', '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 0, 'Agile methodology learner', 1);

-- Generate remaining 430 students using a loop
DECLARE @i INT = 21;
DECLARE @firstName VARCHAR(50), @lastName VARCHAR(50), @email VARCHAR(100);

WHILE @i <= 450
BEGIN
    SET @firstName = CASE (@i % 50)
        WHEN 0 THEN 'John' WHEN 1 THEN 'Jane' WHEN 2 THEN 'Michael' WHEN 3 THEN 'Sarah' 
        WHEN 4 THEN 'David' WHEN 5 THEN 'Laura' WHEN 6 THEN 'Robert' WHEN 7 THEN 'Maria'
        WHEN 8 THEN 'William' WHEN 9 THEN 'Linda' WHEN 10 THEN 'Richard' WHEN 11 THEN 'Patricia'
        WHEN 12 THEN 'Joseph' WHEN 13 THEN 'Jennifer' WHEN 14 THEN 'Thomas' WHEN 15 THEN 'Elizabeth'
        WHEN 16 THEN 'Charles' WHEN 17 THEN 'Susan' WHEN 18 THEN 'Daniel' WHEN 19 THEN 'Jessica'
        WHEN 20 THEN 'Matthew' WHEN 21 THEN 'Karen' WHEN 22 THEN 'Anthony' WHEN 23 THEN 'Nancy'
        WHEN 24 THEN 'Donald' WHEN 25 THEN 'Lisa' WHEN 26 THEN 'Paul' WHEN 27 THEN 'Betty'
        WHEN 28 THEN 'Mark' WHEN 29 THEN 'Helen' WHEN 30 THEN 'George' WHEN 31 THEN 'Sandra'
        WHEN 32 THEN 'Kenneth' WHEN 33 THEN 'Donna' WHEN 34 THEN 'Steven' WHEN 35 THEN 'Carol'
        WHEN 36 THEN 'Edward' WHEN 37 THEN 'Ruth' WHEN 38 THEN 'Brian' WHEN 39 THEN 'Sharon'
        WHEN 40 THEN 'Ronald' WHEN 41 THEN 'Michelle' WHEN 42 THEN 'Kevin' WHEN 43 THEN 'Laura'
        WHEN 44 THEN 'Jason' WHEN 45 THEN 'Stephanie' WHEN 46 THEN 'Jeffrey' WHEN 47 THEN 'Kimberly'
        WHEN 48 THEN 'Ryan' WHEN 49 THEN 'Deborah' ELSE 'Christopher'
    END;
    
    SET @lastName = CASE (@i % 50)
        WHEN 0 THEN 'Smith' WHEN 1 THEN 'Johnson' WHEN 2 THEN 'Williams' WHEN 3 THEN 'Brown'
        WHEN 4 THEN 'Jones' WHEN 5 THEN 'Garcia' WHEN 6 THEN 'Miller' WHEN 7 THEN 'Davis'
        WHEN 8 THEN 'Rodriguez' WHEN 9 THEN 'Martinez' WHEN 10 THEN 'Hernandez' WHEN 11 THEN 'Lopez'
        WHEN 12 THEN 'Gonzalez' WHEN 13 THEN 'Wilson' WHEN 14 THEN 'Anderson' WHEN 15 THEN 'Thomas'
        WHEN 16 THEN 'Taylor' WHEN 17 THEN 'Moore' WHEN 18 THEN 'Jackson' WHEN 19 THEN 'Martin'
        WHEN 20 THEN 'Lee' WHEN 21 THEN 'Perez' WHEN 22 THEN 'Thompson' WHEN 23 THEN 'White'
        WHEN 24 THEN 'Harris' WHEN 25 THEN 'Sanchez' WHEN 26 THEN 'Clark' WHEN 27 THEN 'Ramirez'
        WHEN 28 THEN 'Lewis' WHEN 29 THEN 'Robinson' WHEN 30 THEN 'Walker' WHEN 31 THEN 'Young'
        WHEN 32 THEN 'Allen' WHEN 33 THEN 'King' WHEN 34 THEN 'Wright' WHEN 35 THEN 'Scott'
        WHEN 36 THEN 'Torres' WHEN 37 THEN 'Nguyen' WHEN 38 THEN 'Hill' WHEN 39 THEN 'Flores'
        WHEN 40 THEN 'Green' WHEN 41 THEN 'Adams' WHEN 42 THEN 'Nelson' WHEN 43 THEN 'Baker'
        WHEN 44 THEN 'Hall' WHEN 45 THEN 'Rivera' WHEN 46 THEN 'Campbell' WHEN 47 THEN 'Mitchell'
        WHEN 48 THEN 'Carter' WHEN 49 THEN 'Roberts' ELSE 'Phillips'
    END;
    
    SET @email = LOWER(@firstName) + '.' + LOWER(@lastName) + CAST(@i AS VARCHAR) + '@student.io';
    
    INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, Bio, IsActive)
    VALUES (
        @firstName, 
        @lastName, 
        @email, 
        '$2a$11$qRlR7e7UqZ8xXxXxXxXxO', 
        0, 
        CONCAT('Student ', @i, ' learning to become a software professional.'),
        1
    );
    
    SET @i = @i + 1;
END;