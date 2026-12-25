SELECT u.Id
FROM Users u
INNER JOIN Members m
    ON m.UserId = u.Id
LEFT JOIN Orders o
    ON o.UserId = u.Id
    AND o.Deleted = 0
LEFT JOIN Items i
    ON (
        i.OrderId = o.Id
        AND i.Deleted = 0
    )
