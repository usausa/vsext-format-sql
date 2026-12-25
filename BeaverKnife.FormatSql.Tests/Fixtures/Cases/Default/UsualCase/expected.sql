SELECT
    CASE
        WHEN Status = 1 THEN 'A'
        ELSE 'B'
    END AS Kind,
    CASE
        WHEN Rank > 30 THEN 'A'
        WHEN Rank > 20 THEN 'B'
        WHEN Rank > 10 THEN 'C'
        ELSE 'D'
    END AS Grade
FROM Users
