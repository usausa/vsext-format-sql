WITH a AS (
    SELECT
        Id
    FROM
        Users
    WHERE
        Status = 1
),
b (UserId, Cnt) AS (
    SELECT
        UserId,
        COUNT(*)
    FROM
        Orders
    GROUP BY
        UserId
)
SELECT
    a.Id,
    b.Cnt
FROM
    a
LEFT JOIN b ON
    b.UserId = a.Id
