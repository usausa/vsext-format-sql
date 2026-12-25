SELECT
    Id,
    Name,
    Price * 2 AS Price
FROM Users
WHERE
    Status = 1
    AND (Kind = 'A' OR Kind = 'B')
ORDER BY Name
LIMIT 10 OFFSET 0
