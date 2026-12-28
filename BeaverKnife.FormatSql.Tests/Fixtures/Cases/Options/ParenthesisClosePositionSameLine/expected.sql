SELECT Id
FROM Users
WHERE
    Status = 1
    AND (
        Kind = 'A'
        OR Kind = 'B')
    AND NOT (
        (Rank > 10 AND Price > 100)
        OR Remarks IS NULL)
