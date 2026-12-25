SELECT
    Id,
    Name
FROM Users
WHERE
    Id = 1
    AND Status = 1;
UPDATE Users
SET Name = 'A'
WHERE Id = 1;
DELETE FROM Users
WHERE Id = 1
