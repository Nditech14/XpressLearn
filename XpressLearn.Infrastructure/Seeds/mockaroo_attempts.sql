-- Clean Attempts Data
-- IsCompleted: 1=True (completed), 0=False (in progress)

INSERT INTO Attempts (UserId, CourseId, Score, ProgressPercent, IsCompleted, StartedAt, CompletedAt, LastAccessedAt) VALUES
(1, 1, 85.50, 85, 0, DATEADD(day, -30, GETDATE()), NULL, DATEADD(day, -5, GETDATE())),
(2, 2, 92.00, 100, 1, DATEADD(day, -60, GETDATE()), DATEADD(day, -55, GETDATE()), DATEADD(day, -50, GETDATE())),
(3, 3, 67.25, 67, 0, DATEADD(day, -45, GETDATE()), NULL, DATEADD(day, -20, GETDATE())),
(4, 4, 78.00, 78, 0, DATEADD(day, -90, GETDATE()), NULL, DATEADD(day, -10, GETDATE())),
(5, 5, 95.50, 95, 1, DATEADD(day, -120, GETDATE()), DATEADD(day, -115, GETDATE()), DATEADD(day, -100, GETDATE())),
(6, 6, 45.00, 45, 0, DATEADD(day, -80, GETDATE()), NULL, DATEADD(day, -40, GETDATE())),
(7, 7, 88.00, 88, 0, DATEADD(day, -25, GETDATE()), NULL, DATEADD(day, -10, GETDATE())),
(8, 8, 100.00, 100, 1, DATEADD(day, -200, GETDATE()), DATEADD(day, -195, GETDATE()), DATEADD(day, -190, GETDATE())),
(9, 9, 72.50, 72, 0, DATEADD(day, -150, GETDATE()), NULL, DATEADD(day, -80, GETDATE())),
(10, 10, 63.00, 63, 0, DATEADD(day, -110, GETDATE()), NULL, DATEADD(day, -60, GETDATE()));

-- Generate 490 more attempts
DECLARE @a INT = 11;
DECLARE @userId INT, @courseId INT, @score DECIMAL(5,2), @progress INT, @completed BIT, @startDate DATETIME, @completeDate DATETIME, @lastDate DATETIME;

WHILE @a <= 500
BEGIN
    SET @userId = (@a % 450) + 1;
    SET @courseId = (@a % 500) + 1;
    SET @score = ROUND(10 + (RAND() * 90), 2);
    SET @progress = CAST(@score AS INT);
    SET @completed = CASE WHEN @progress >= 90 THEN 1 ELSE 0 END;
    SET @startDate = DATEADD(day, -CAST(RAND() * 365 AS INT), GETDATE());
    SET @completeDate = CASE WHEN @completed = 1 THEN DATEADD(hour, CAST(RAND() * 72 AS INT), @startDate) ELSE NULL END;
    SET @lastDate = DATEADD(day, CAST(RAND() * 30 AS INT), @startDate);
    
    INSERT INTO Attempts (UserId, CourseId, Score, ProgressPercent, IsCompleted, StartedAt, CompletedAt, LastAccessedAt)
    VALUES (@userId, @courseId, @score, @progress, @completed, @startDate, @completeDate, @lastDate);
    
    SET @a = @a + 1;
END;