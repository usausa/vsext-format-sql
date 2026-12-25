SELECT
    CASE
        WHEN Status = 1 THEN 'A'
        ELSE 'B'
    END AS Status,
    CASE Kind
        WHEN 1 THEN 'X'
        WHEN 2 THEN 'Y'
    END AS Kind
FROM Users
WHERE
    Rank =
        CASE
            WHEN Kind = 1 THEN 10
        END
