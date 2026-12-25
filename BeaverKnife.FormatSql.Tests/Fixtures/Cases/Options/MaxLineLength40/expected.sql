SELECT u.Id, u.Name FROM Users u;
SELECT u.Id
FROM Users u
WHERE u.Id = 10;
SELECT u.Id
FROM Users u
LEFT JOIN Orders o ON o.UserId = u.Id
WHERE
    u.Kind IN (
        'A',
        'B',
        'C',
        'D',
        'E',
        'F'
    )
    AND (u.Status = 1 OR u.Rank > 10)
    AND (
        u.Status = 2
        OR u.Rank > 20
        OR u.Remarks IS NULL
    )
