SELECT
    Id,
    CASE
        WHEN Status = 1 THEN 'A'
        ELSE 'B'
    END AS Kind,
    COALESCE(Name, 'C') AS Name
FROM Users
WHERE Id IN (
    SELECT UserId
    FROM Members
    WHERE GroupId = 10
)
