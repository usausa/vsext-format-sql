SELECT
    Id,
    CASE
        WHEN (Kind = 1) AND (Deleted = 0) THEN 'A'
        WHEN (Kind = 2) OR (Kind = 3) THEN 'B'
    END AS Label
FROM Users
INNER JOIN Groups
    ON (Groups.Id = Users.GroupId)
    AND (Groups.Deleted = 0)
WHERE
    (IsActive = 1)
    AND ((Value1 > 0) OR (Value2 > 0))
    AND (Age BETWEEN 20 AND 30)
