SELECT u.Id
FROM Users u
JOIN
    Members m ON m.UserId = u.Id
LEFT JOIN
    Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
JOIN (
    SELECT UserId
    FROM Logs
) l ON l.UserId = u.Id
CROSS APPLY
    GetItems(u.Id) i
