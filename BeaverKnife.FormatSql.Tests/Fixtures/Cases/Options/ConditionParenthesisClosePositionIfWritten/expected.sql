SELECT Id
FROM Users
WHERE
    (
        Kind = 'A'
        OR Kind = 'B')
    AND (
        Rank > 10
        OR Price > 100
    )
    AND (Status = 1 OR Remarks IS NULL)
