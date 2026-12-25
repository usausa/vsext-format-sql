INSERT INTO Logs (Id)
WITH a AS (
    SELECT Id
    FROM Users
    WHERE Status = 1
)
SELECT Id
FROM a
