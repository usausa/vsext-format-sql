SELECT
    Id,
    (
        CASE
            WHEN Rank > 10 THEN 1
            ELSE 0
        END) AS Kind,
    (CASE
        WHEN Price > 10 THEN 1
        ELSE 0
    END) AS Grade
FROM Users
WHERE
    Status = 1
    AND (
        Kind = 'A'
        OR Kind = 'B')
    AND (Rank > 10
        OR Price > 100)
    AND (Id IN (
        SELECT UserId
        FROM Members
    ))
