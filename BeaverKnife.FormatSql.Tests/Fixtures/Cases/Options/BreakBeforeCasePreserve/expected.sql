SELECT Id
FROM Users
WHERE
    Rank =
        CASE
            WHEN Kind = 1 THEN 10
        END
    AND Status = CASE
        WHEN Kind = 2 THEN 1
        ELSE 0
    END
