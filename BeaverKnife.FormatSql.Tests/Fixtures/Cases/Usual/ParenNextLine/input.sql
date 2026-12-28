UPDATE
    Users
SET
    Rank =
        CASE
            WHEN Status = 1 THEN 10
            WHEN Status = 2 THEN 20
            ELSE 0
        END
WHERE
    Id IN
        (
            SELECT
                UserId
            FROM
                Orders
            WHERE
                CreatedAt =
                    (SELECT MAX(CreatedAt) FROM Orders)
            GROUP BY
                UserId
        )
