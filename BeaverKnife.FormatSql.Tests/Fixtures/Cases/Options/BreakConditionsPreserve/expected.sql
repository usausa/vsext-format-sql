SELECT Id
FROM Users
WHERE
    Status = 1
    AND Kind = 'A'
    AND Rank > 10;
UPDATE Users
SET Name = 'A'
WHERE Id = 1 AND Status = 1
