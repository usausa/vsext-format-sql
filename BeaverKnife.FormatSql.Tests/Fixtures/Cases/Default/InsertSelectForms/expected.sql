INSERT INTO Logs (Id, Name) SELECT Id, Name FROM Users WHERE Kind = 1;
INSERT INTO Logs (Id, Name)
SELECT
    Id,
    Name
FROM Users;
INSERT INTO Logs (Id)
(
    SELECT Id
    FROM Users
);
INSERT INTO Logs (Id)
SELECT Id
FROM Users
UNION ALL
SELECT Id
FROM Members
ORDER BY Id;
INSERT /*+ append */ INTO Logs (Id)
SELECT /*+ parallel(4) */ Id
FROM Users;
INSERT INTO Logs (Id)
WITH a AS (
    SELECT Id
    FROM Users
    WHERE Kind = 1
)
SELECT Id
FROM a;
INSERT INTO Logs (Id)
OUTPUT inserted.Id
SELECT Id
FROM Users;
INSERT INTO Logs
SELECT TOP (10)
    Id,
    Name
FROM Users
