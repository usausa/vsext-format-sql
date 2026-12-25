SELECT
    u.Id,
    u.Name,
    COUNT(*) AS Cnt
FROM
    Users u
INNER JOIN Members m ON
    m.UserId = u.Id
LEFT JOIN Orders o ON
    o.UserId = u.Id
    AND o.Deleted = 0
WHERE
    u.Status = 1
GROUP BY
    u.Id,
    u.Name
