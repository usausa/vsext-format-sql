SELECT
    u.Id,
    o.Total
FROM
    Users u
LEFT JOIN (
    SELECT
        UserId,
        SUM(Price) AS Total
    FROM
        Orders
    GROUP BY
        UserId
    ) o ON
    o.UserId = u.Id
