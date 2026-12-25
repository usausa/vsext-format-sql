SELECT
    u.Id,
    (SELECT COUNT(*) FROM Orders o WHERE o.UserId = u.Id) AS Orders
FROM (
    SELECT Id
    FROM Users
) u
WHERE
    u.Id IN (SELECT UserId FROM Members)
    AND EXISTS (
        SELECT 1
        FROM Logs l
        WHERE l.UserId = u.Id
    )
