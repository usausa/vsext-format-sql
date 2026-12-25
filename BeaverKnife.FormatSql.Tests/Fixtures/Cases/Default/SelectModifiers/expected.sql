SELECT DISTINCT Kind, Status FROM Users;
SELECT DISTINCT
    Kind,
    Status
FROM Users;
SELECT TOP 10
    Id,
    Name
FROM Users;
SELECT TOP (10) PERCENT WITH TIES
    Id,
    Name
FROM Users
ORDER BY Rank;
SELECT DISTINCT ON (Kind)
    Id,
    Name
FROM Users;
SELECT /*+ INDEX(Users IX_Name) */
    Id,
    Name
FROM Users;
SELECT ALL Id
FROM Users
