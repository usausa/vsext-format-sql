SELECT
    Id,
    CASE WHEN Status = 1 THEN 'A' ELSE 'B' END AS Kind,
    CASE
        WHEN Rank > 20 THEN 'A'
        WHEN Rank > 10 THEN 'B'
        ELSE 'C'
    END AS Grade
FROM (
    SELECT *
    FROM Users
    WHERE Status = 1
) t
WHERE Id IN (SELECT UserId FROM Members WHERE GroupId = 10)
