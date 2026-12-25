SELECT u.Id
FROM Users u
INNER JOIN (
    SELECT
        UserId,
        SUM(Price) AS Total
    FROM Orders
    GROUP BY UserId
    ) o ON o.UserId = u.Id
