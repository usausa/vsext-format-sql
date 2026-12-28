WITH a AS (
    SELECT
        Id
    FROM
        Users
    WHERE
        Status = 1
),

b AS (
    SELECT
        UserId
    FROM
        Orders
)

SELECT
    a.Id
FROM
    a
INNER JOIN b ON
    b.UserId = a.Id
