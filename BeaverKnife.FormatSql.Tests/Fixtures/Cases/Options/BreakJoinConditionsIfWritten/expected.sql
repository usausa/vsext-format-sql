SELECT u.Id
FROM Users u
JOIN Members m ON m.UserId = u.Id
    AND m.Deleted = 0
LEFT JOIN Orders o
    ON o.UserId = u.Id
JOIN Items i
    ON i.OrderId = o.Id
JOIN Logs l
    USING (UserId)
