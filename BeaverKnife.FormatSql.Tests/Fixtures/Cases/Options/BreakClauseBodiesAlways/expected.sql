SELECT
    Id,
    Name
FROM
    Users
WHERE
    Status = 1
    AND Kind = 'A'
GROUP BY
    Id,
    Name
ORDER BY
    Id
