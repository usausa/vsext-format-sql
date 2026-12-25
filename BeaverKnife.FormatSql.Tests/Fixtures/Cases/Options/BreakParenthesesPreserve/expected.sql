SELECT
    COALESCE(
        Name,
        Kana,
        '-'
    ),
    LEFT(Name, 1),
    SUM(Price) OVER (
        PARTITION BY Kind
        ORDER BY Id
    )
FROM Users
WHERE
    Kind IN (
        1,
        2,
        3
    )
    AND (Status = 1 OR Status = 2)
    AND (
        Rank = 1
        OR Rank = 2
    )
