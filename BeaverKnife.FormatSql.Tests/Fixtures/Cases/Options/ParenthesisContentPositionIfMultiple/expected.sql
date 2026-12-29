SELECT
    Id,
    (CASE
        WHEN Rank > 10 THEN 1
        ELSE 0
    END) AS Kind
FROM Users
WHERE
    Status = 1
    AND (
        Kind = 'A'
        OR Kind = 'B')
    AND (Id IN (
        SELECT UserId
        FROM Members
    ))
