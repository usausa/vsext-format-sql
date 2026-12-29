INSERT INTO Users
    (Id, Name)
VALUES
    (1, 'A'),
    (2, 'B');
INSERT INTO Users (Id, Name)
VALUES (1, 'A');
INSERT INTO Users (Id, Name)
SELECT
    Id,
    Name
FROM Members;
