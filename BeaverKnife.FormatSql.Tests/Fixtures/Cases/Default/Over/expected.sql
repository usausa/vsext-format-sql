SELECT
    Id,
    ROW_NUMBER() OVER (PARTITION BY UserId ORDER BY CreatedAt DESC) AS No,
    SUM(Price) OVER (
        PARTITION BY UserId
        ORDER BY CreatedAt
        ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
    ) AS Total
FROM Orders
