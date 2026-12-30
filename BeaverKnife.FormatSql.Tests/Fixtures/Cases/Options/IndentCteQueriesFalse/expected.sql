WITH a AS (
SELECT Id
FROM Users
WHERE Id IN (
    SELECT UserId
    FROM Members
)
),
b AS (
SELECT Id
FROM Members
)
SELECT Id
FROM a
