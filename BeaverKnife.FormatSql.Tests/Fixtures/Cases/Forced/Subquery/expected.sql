SELECT
    t.Id,
    o.Total
FROM (
    SELECT
        Id
    FROM
        Users
    WHERE
        Status = 1
) t
INNER JOIN (
    SELECT
        UserId,
        SUM(Price) AS Total
    FROM
        Orders
    GROUP BY
        UserId
) o ON
    o.UserId = t.Id
WHERE
    t.Id NOT IN (
        SELECT
            UserId
        FROM
            Members
    )
    AND EXISTS (
        SELECT
            *
        FROM
            Orders o
        INNER JOIN Items i ON
            i.OrderId = o.Id
        WHERE
            o.UserId = t.Id
    )
