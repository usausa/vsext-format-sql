SELECT
    u.Id,
    u.Name
FROM Users u
LEFT JOIN Orders o ON o.UserId = u.Id
WHERE
    u.Deleted = 0
    AND u.Id IN (
        SELECT UserId
        FROM Members
        WHERE GroupId = 10
    )
ORDER BY u.Id
